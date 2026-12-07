// STEP 4 - THE LOGIN / REGISTER PAGE
import { useState } from 'react';
import type { FormEvent } from 'react';
import { Navigate } from 'react-router-dom';
import { useAuth } from '../auth/useAuth';
import { ApiError } from '../api/client';

type Mode = 'login' | 'register';

export default function LoginPage() {
  const { user, login, register } = useAuth();

  // STATE: values React remembers and re-draws the screen for when they change.
  const [mode, setMode] = useState<Mode>('login');
  const [fullName, setFullName] = useState('');
  const [email, setEmail] = useState('');
  const [password, setPassword] = useState('');
  const [error, setError] = useState<string | null>(null);
  const [loading, setLoading] = useState(false);

  // Already logged in? Skip this page and go to the board.
  if (user) {
    return <Navigate to="/" replace />;
  }

  // Runs when the form is submitted.
  async function handleSubmit(event: FormEvent<HTMLFormElement>) {
    event.preventDefault(); // stop the browser's default full page reload
    setError(null);
    setLoading(true);

    try {
      if (mode === 'login') {
        await login(email, password);
      } else {
        await register(fullName, email, password);
      }
      // On success the user state changes, and the <Navigate> above sends us to "/".
    } catch (err) {
      if (err instanceof ApiError) {
        setError(err.message); // e.g. "Invalid email or password."
      } else {
        setError('Could not reach the server. Is the API running?');
      }
    } finally {
      setLoading(false);
    }
  }

  function switchMode() {
    setMode(mode === 'login' ? 'register' : 'login');
    setError(null);
  }

  return (
    <div className="auth-page">
      <form className="auth-card" onSubmit={handleSubmit}>
        <h1>Job Tracker</h1>
        <p className="subtitle">
          {mode === 'login' ? 'Log in to your account' : 'Create your account'}
        </p>

        {/* Only show the name box when registering. */}
        {mode === 'register' && (
          <label className="field">
            Full name
            <input
              type="text"
              value={fullName}
              onChange={(e) => setFullName(e.target.value)}
              required
              maxLength={100}
              autoComplete="name"
            />
          </label>
        )}

        <label className="field">
          Email
          <input
            type="email"
            value={email}
            onChange={(e) => setEmail(e.target.value)}
            required
            autoComplete="email"
          />
        </label>

        <label className="field">
          Password
          <input
            type="password"
            value={password}
            onChange={(e) => setPassword(e.target.value)}
            required
            minLength={mode === 'register' ? 8 : undefined}
            autoComplete={mode === 'login' ? 'current-password' : 'new-password'}
          />
        </label>

        {error && (
          <div className="error" role="alert">
            {error}
          </div>
        )}

        <button type="submit" className="primary" disabled={loading}>
          {loading ? 'Please wait...' : mode === 'login' ? 'Log in' : 'Create account'}
        </button>

        <p className="switch">
          {mode === 'login' ? 'No account yet? ' : 'Already registered? '}
          <button type="button" className="link" onClick={switchMode}>
            {mode === 'login' ? 'Create one' : 'Log in'}
          </button>
        </p>
      </form>
    </div>
  );
}