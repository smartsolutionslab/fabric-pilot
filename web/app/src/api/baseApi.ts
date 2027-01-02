import {
  type BaseQueryFn,
  createApi,
  type FetchArgs,
  fetchBaseQuery,
  type FetchBaseQueryError,
  type FetchBaseQueryMeta,
} from '@reduxjs/toolkit/query/react';
import { httpStatus } from './httpStatus';
import { accessToken } from '@/auth/accessToken';
import { reauthorize } from '@/auth/reauthorize';
import openApi from '../../openapi.json';

/** Sets what every request carries. */
function prepareHeaders(headers: Headers) {
  const token = accessToken();
  if (token) {
    headers.set('Authorization', `Bearer ${token}`);
  }
  return headers;
}

const isFile = (value: unknown) => value instanceof Blob;

/**
 * A body that carries a file (a multipart/form-data endpoint: the generated client types it as an object) is sent as
 * form data, one field per value and one part per file; any other body is left to be sent as JSON, unless the
 * endpoint always takes a form.
 */
export function withFiles(body: unknown, always = false): unknown {
  if (typeof body !== 'object' || body === null || body instanceof FormData) {
    return body;
  }
  const values = Object.entries(body);
  if (!always && !values.some(([, value]) => isFile(value) || (Array.isArray(value) && value.some(isFile)))) {
    return body;
  }

  const form = new FormData();
  for (const [name, value] of values) {
    for (const part of Array.isArray(value) ? value : [value]) {
      if (part !== undefined && part !== null) {
        form.append(name, isFile(part) ? (part as Blob) : String(part));
      }
    }
  }
  return form;
}

interface Operation {
  requestBody?: { content?: Record<string, unknown> };
}

/** Every operation the API takes as multipart form data, read from the document the client is generated from. */
const formOperations = Object.entries(openApi.paths as Record<string, Record<string, Operation>>).flatMap(
  ([path, operations]) =>
    Object.entries(operations)
      .filter(([, operation]) => operation.requestBody?.content?.['multipart/form-data'] !== undefined)
      .map(([method]) => ({
        method: method.toUpperCase(),
        path: new RegExp(`^${path.replace(/\{[^/}]+\}/g, '[^/]+')}$`),
      })),
);

/**
 * The body as the endpoint takes it: form data for an operation the API takes as multipart form data, files or not,
 * and for any body carrying files; JSON otherwise.
 */
export function requestBody({ url, method = 'GET', body }: Pick<FetchArgs, 'url' | 'method' | 'body'>): unknown {
  const path = url.split('?')[0];
  const takesForm = formOperations.some(
    (operation) => operation.method === method.toUpperCase() && operation.path.test(path ?? ''),
  );
  return withFiles(body, takesForm);
}

/** JSON (problem details included) as JSON, an empty answer as null, a file as a Blob of its bytes. */
export async function readResponse(response: Response): Promise<unknown> {
  const type = response.headers.get('Content-Type') ?? '';
  if (type.includes('json') || type === '') {
    const text = await response.text();
    return text.length > 0 ? JSON.parse(text) : null;
  }
  if (type.startsWith('text/')) {
    return response.text();
  }
  return response.blob();
}

const fetchFromHost = fetchBaseQuery({ baseUrl: '/api', prepareHeaders, responseHandler: readResponse });

type BaseQuery = BaseQueryFn<string | FetchArgs, unknown, FetchBaseQueryError, object, FetchBaseQueryMeta>;

// Typed with fetchBaseQuery's own error, so a hook's error carries the HTTP status (useCanManage reads a 403 from it).
const baseQuery: BaseQuery = (args, api, extraOptions) =>
  fetchFromHost(typeof args === 'string' ? args : { ...args, body: requestBody(args) }, api, extraOptions);

/**
 * Whether another request renewed the token while the one sent with these headers was under way; false when the base
 * query does not say what it sent.
 */
function renewedSince(sent: Headers | undefined) {
  const current = prepareHeaders(new Headers()).get('Authorization');
  return sent !== undefined && current !== null && current !== sent.get('Authorization');
}

/**
 * Asks once more when the host answers 401 to a token that still looked valid here and the sign-in client renews it,
 * and sends the user to sign in again when it cannot. One another request renewed meanwhile is not renewed again: that
 * could fail and sign out a user whose token is valid.
 */
export function withReauthorization(send: BaseQuery): BaseQuery {
  return async (args, api, extraOptions) => {
    let result = await send(args, api, extraOptions);
    const refused = httpStatus(result.error) === 401;
    if (refused && (renewedSince(result.meta?.request.headers) || (await reauthorize.renew()))) {
      result = await send(args, api, extraOptions);
    }
    if (httpStatus(result.error) === 401) {
      reauthorize.signIn();
    }
    return result;
  };
}

/** The API the generated endpoints (src/api/generated.ts) are injected into; /api reaches the host. */
export const baseApi = createApi({
  baseQuery: withReauthorization(baseQuery),
  endpoints: () => ({}),
});
