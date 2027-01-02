import { useLocation, useNavigate, useSearchParams } from 'react-router';

/** The host's limits (src/Kernel's Page and PageSize): a page from 1, a page size from 1 to 100. */
const maximumPage = 21_474_837;
const maximumPageSize = 100;

/** The host's own page size, PageSize.Default in src/Kernel. */
export const defaultPageSize = 20;

/** A whole number from 1 to the maximum as the address spells it; anything else is not one. */
function parse(value: string | null, maximum: number): number | undefined {
  if (value === null || !/^[1-9]\d*$/.test(value)) {
    return undefined;
  }

  const number = Number(value);
  return number <= maximum ? number : undefined;
}

/** A list's page and page size, read from the address and written back to it. */
export interface PageAddress {
  page: number;
  pageSize: number;
  /** Puts the page in the address, a new history entry, so Back returns to the page before. */
  goToPage: (page: number) => void;
  /** Puts the page size in the address and starts again from the first page. */
  choosePageSize: (pageSize: number) => void;
}

/**
 * The list's page and page size from the address, `?page=3&pageSize=50`, so a link, a reload and Back show the same
 * rows. A value the host would refuse reads as the default; the defaults stay out of the address, and the rest of the
 * address (a filter, a sort, the fragment) is kept.
 */
export function usePageAddress(listPageSize = defaultPageSize): PageAddress {
  const [search] = useSearchParams();
  const { hash } = useLocation();
  const navigate = useNavigate();
  const page = parse(search.get('page'), maximumPage) ?? 1;
  const pageSize = parse(search.get('pageSize'), maximumPageSize) ?? listPageSize;

  // Through navigate, not setSearchParams, which leaves the address's fragment behind.
  const write = (nextPage: number, nextPageSize: number) => {
    const next = new URLSearchParams(search);
    if (nextPage === 1) {
      next.delete('page');
    } else {
      next.set('page', String(nextPage));
    }
    if (nextPageSize === listPageSize) {
      next.delete('pageSize');
    } else {
      next.set('pageSize', String(nextPageSize));
    }
    void navigate({ search: next.size === 0 ? '' : `?${next}`, hash });
  };

  return {
    page,
    pageSize,
    goToPage: (nextPage) => write(nextPage, pageSize),
    choosePageSize: (nextPageSize) => write(1, nextPageSize),
  };
}
