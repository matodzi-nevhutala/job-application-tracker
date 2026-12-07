// AUTH PROVIDER (updated: logout is now wrapped in useCallback)
// Wraps the whole app and holds the login logic. It calls our C# API,
// saves the token, and remembers who is logged in.
import { useCallback, useState } from 'react';
import type { ReactNode } from 'react';
import { AuthContext } from './AuthContext';
import { apiRequest, tokenStorage } from '../api/client';
import type { AuthResponse, User } from '../types';

const USER_KEY = 'jobtracker_user';

// On page refresh, React forgets everything in memory. So we read the saved
// user from the browser's storage to keep you logged in.
function loadUser(): User | null {
  const raw = localStorage.getItem(USER_KEY);
  if (!raw || !tokenStorage.get()) return null;
  try {
    return JSON.parse(raw) as User;
  } catch {
    return null;
  }
}

export function AuthProvider({ children }: { children: ReactNode }) {
  // useState = a value React remembers. When setUser runs, the screen updates.
  const [user, setUser] = useState<User | null>(loadUser);

  // Save the token and user in the browser, and in React's memory.
  function saveSession(response: AuthResponse) {
    tokenStorage.set(response.token);
    const loggedInUser: User = { fullName: response.fullName, email: response.email };
    localStorage.setItem(USER_KEY, JSON.stringify(loggedInUser));
    setUser(loggedInUser);
  }

  async function login(email: string, password: string) {
    const response = await apiRequest<AuthResponse>('/api/Auth/login', {
      method: 'POST',
      body: JSON.stringify({ email, password }),
    });
    saveSession(response);
  }

  async function register(fullName: string, email: string, password: string) {
    const response = await apiRequest<AuthResponse>('/api/Auth/register', {
      method: 'POST',
      body: JSON.stringify({ fullName, email, password }),
    });
    saveSession(response);
  }

  // useCallback keeps ONE stable copy of this function between screen updates.
  // That matters because the board page uses logout inside a useEffect, and a
  // function that changes on every update would make that effect run over and over.
  const logout = useCallback(() => {
    tokenStorage.clear();
    localStorage.removeItem(USER_KEY);
    setUser(null);
  }, []);

  // Everything inside <AuthContext.Provider> can read these four values.
  return (
    <AuthContext.Provider value={{ user, login, register, logout }}>
      {children}
    </AuthContext.Provider>
  );
}