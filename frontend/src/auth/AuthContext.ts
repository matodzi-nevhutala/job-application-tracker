// STEP 3 - AUTH CONTEXT (part 1 of 3)
// A React "context" is a shared box of data that ANY component can read,
// without passing it down through every parent. We use it for "who is logged in".
// (Split into 3 small files so the editor's React checks stay happy.)
import { createContext } from 'react';
import type { User } from '../types';

export interface AuthContextValue {
  user: User | null; // null = nobody is logged in
  login: (email: string, password: string) => Promise<void>;
  register: (fullName: string, email: string, password: string) => Promise<void>;
  logout: () => void;
}

// "undefined" is the default, so we can detect a component used outside the provider.
export const AuthContext = createContext<AuthContextValue | undefined>(undefined);