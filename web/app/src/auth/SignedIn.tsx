import { type ReactNode, useEffect, useState } from 'react';
import { hasAuthParams, useAuth } from 'react-oidc-context';
import { signInAgainThrough } from './reauthorize';

/**
 * Renders its children for a signed-in user and sends everyone else to the identity provider. Who is signed in, and
 * Sign out, are in the app shell's user menu (UserMenu.tsx).
 */
export function SignedIn({ children }: { children: ReactNode }) {
  const auth = useAuth();
  // When the host refuses a token no renewal cures, the API client asks for a sign-in (src/auth/reauthorize.ts): it
  // starts here like the first, once, never while signing out, and a redirect that fails is shown.
  const [refused, setRefused] = useState(false);
  useEffect(() => signInAgainThrough(() => setRefused(true)), []);
  const mustSignIn =
    (!auth.isAuthenticated || refused) && !auth.isLoading && !auth.activeNavigator && !auth.error && !hasAuthParams();

  useEffect(() => {
    if (mustSignIn) {
      void auth.signinRedirect();
    }
  }, [mustSignIn, auth]);

  if (auth.error) {
    return <p role="alert">Sign-in failed: {auth.error.message}</p>;
  }
  if (!auth.isAuthenticated) {
    return <p>Signing in…</p>;
  }

  return children;
}
