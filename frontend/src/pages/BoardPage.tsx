// STEP 5 - THE BOARD PAGE (a placeholder for now)
// The real board with columns comes next. For now this page proves the whole chain works:
// login -> token saved -> token sent -> API answers with YOUR data.
import { useEffect, useState } from 'react';
import { useAuth } from '../auth/useAuth';
import { apiRequest } from '../api/client';

export default function BoardPage() {
  const { user, logout } = useAuth();
  const [count, setCount] = useState<number | null>(null);
  const [error, setError] = useState<string | null>(null);

  // useEffect runs once when the page first appears.
  // Here we ask the API for our applications (the token is added automatically).
  useEffect(() => {
    apiRequest<unknown[]>('/api/Applications')
      .then((items) => setCount(items.length))
      .catch(() => setError('Could not load your applications.'));
  }, []);

  return (
    <div className="page">
      <header className="topbar">
        <h1>Job Tracker</h1>
        <div className="topbar-right">
          <span>{user?.fullName}</span>
          <button type="button" onClick={logout}>
            Log out
          </button>
        </div>
      </header>

      <main className="content">
        <h2>Welcome, {user?.fullName}</h2>
        {error && <div className="error">{error}</div>}
        {count !== null && (
          <p>
            Your token works. The API says you have <strong>{count}</strong> application
            {count === 1 ? '' : 's'}.
          </p>
        )}
        <p className="muted">Your job board will appear here in the next step.</p>
      </main>
    </div>
  );
}