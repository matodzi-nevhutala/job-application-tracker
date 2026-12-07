// STEP 3 - useAuth HOOK (part 3 of 3)
// A "hook" is a function components call to get something from React.
// Any component can now write:  const { user, login, logout } = useAuth();
import { useContext } from 'react';
import { AuthContext } from './AuthContext';

export function useAuth() {
  const context = useContext(AuthContext);
  if (!context) {
    throw new Error('useAuth must be used inside <AuthProvider>');
  }
  return context;
}