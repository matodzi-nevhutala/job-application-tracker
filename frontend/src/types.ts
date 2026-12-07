// STEP 1 - TYPES
// TypeScript lets us describe the SHAPE of the data coming from our API.
// These match the C# DTOs exactly (AuthResponse.cs). If we make a typo later,
// for example "response.tokn", the editor underlines it in red straight away.

// What the API sends back after a successful register or login.
export interface AuthResponse {
  token: string;
  expiresAt: string; // dates arrive as text (ISO format)
  fullName: string;
  email: string;
}

// The little bit about the logged-in person that we keep in the browser.
export interface User {
  fullName: string;
  email: string;
}