// STEP 2 - THE API CLIENT
// ONE place that knows how to talk to our C# API. Every page uses apiRequest()
// instead of writing fetch(...) over and over.

// The API address comes from the .env.development file (VITE_API_URL).
const API_URL = import.meta.env.VITE_API_URL as string;

// ---- Saving the login token in the browser ----
// localStorage keeps text in the browser even after you close the tab.
// (Good enough for learning and a portfolio. Big production apps often use
// secure cookies instead. We can mention that trade-off in the README.)
const TOKEN_KEY = 'jobtracker_token';

export const tokenStorage = {
  get: () => localStorage.getItem(TOKEN_KEY),
  set: (token: string) => localStorage.setItem(TOKEN_KEY, token),
  clear: () => localStorage.removeItem(TOKEN_KEY),
};

// ---- A custom error that remembers the HTTP status (401, 409, 400...) ----
export class ApiError extends Error {
  status: number;

  constructor(status: number, message: string) {
    super(message);
    this.status = status;
  }
}

// Turns an error response from the API into one readable sentence.
// The API replies in two styles: plain text ("Invalid email or password.")
// and JSON for validation errors ({ errors: { Password: ["..."] } }).
async function readErrorMessage(response: Response): Promise<string> {
  const text = await response.text();
  try {
    const data = JSON.parse(text);
    if (data.errors) {
      const messages = Object.values(data.errors as Record<string, string[]>).flat();
      if (messages.length > 0) return messages.join(' ');
    }
    if (data.title) return data.title as string;
  } catch {
    // It was not JSON, so it is plain text. Fall through and return it below.
  }
  return text || `Request failed (${response.status})`;
}

// The main function. <T> means "the type of data we expect back".
// Example: apiRequest<AuthResponse>('/api/Auth/login', { method: 'POST', body: ... })
export async function apiRequest<T>(path: string, options: RequestInit = {}): Promise<T> {
  const headers = new Headers(options.headers);
  headers.set('Content-Type', 'application/json');

  // If we are logged in, show the token on EVERY request (the "wristband").
  const token = tokenStorage.get();
  if (token) {
    headers.set('Authorization', `Bearer ${token}`);
  }

  const response = await fetch(`${API_URL}${path}`, { ...options, headers });

  if (!response.ok) {
    throw new ApiError(response.status, await readErrorMessage(response));
  }

  // 204 = "success, nothing to send back", so there is no JSON to read.
  if (response.status === 204) {
    return undefined as T;
  }

  return (await response.json()) as T;
}