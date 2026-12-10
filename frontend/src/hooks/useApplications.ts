// A CUSTOM HOOK: shared logic for loading and changing the user's job applications.
// The Applications, Board and Insights pages all use it, so the loading, adding,
// editing, moving and deleting code is written ONCE instead of three times.
import { useEffect, useState } from 'react';
import { useAuth } from '../auth/useAuth';
import { ApiError } from '../api/client';
import {
  createApplication,
  deleteApplication,
  getApplications,
  updateApplication,
  updateStatus,
} from '../api/applications';
import type { ApplicationInput, ApplicationStatus, JobApplication } from '../types';

export function useApplications() {
  const { logout } = useAuth();

  const [applications, setApplications] = useState<JobApplication[]>([]);
  const [loading, setLoading] = useState(true);
  const [error, setError] = useState<string | null>(null);

  // LOAD once, when the page that uses this hook first appears.
  useEffect(() => {
    getApplications()
      .then(setApplications)
      .catch((err) => {
        if (err instanceof ApiError && err.status === 401) {
          logout(); // the token expired or is invalid, so go back to the login page
        } else {
          setError('Could not load your applications. Is the API running?');
        }
      })
      .finally(() => setLoading(false));
  }, [logout]);

  // ADD a new application. Returns it, so the caller can select it.
  async function create(input: ApplicationInput) {
    const created = await createApplication(input);
    setApplications((prev) => [created, ...prev]);
    return created;
  }

  // EDIT an application.
  async function update(id: number, input: ApplicationInput) {
    await updateApplication(id, input);
    // Update our local copy so the screen changes instantly.
    setApplications((prev) =>
      prev.map((a) => (a.id === id ? { ...a, ...input, updatedAt: new Date().toISOString() } : a)),
    );
  }

  // MOVE an application to another status.
  // "Optimistic update": change it on screen FIRST so it feels instant,
  // then tell the API. If the API says no, put it back.
  async function move(application: JobApplication, status: ApplicationStatus) {
    if (application.status === status) return;

    const before = applications;
    setApplications((prev) => prev.map((a) => (a.id === application.id ? { ...a, status } : a)));

    try {
      await updateStatus(application.id, status);
    } catch {
      setApplications(before);
      setError('Could not move that application. Please try again.');
    }
  }

  // DELETE an application. (The page asks "are you sure?" before calling this.)
  async function remove(application: JobApplication) {
    await deleteApplication(application.id);
    setApplications((prev) => prev.filter((a) => a.id !== application.id));
  }

  // After an AI analysis runs, show its new score in the list straight away.
  function setMatchScore(id: number, score: number) {
    setApplications((prev) => prev.map((a) => (a.id === id ? { ...a, matchScore: score } : a)));
  }

  return { applications, loading, error, setError, create, update, move, remove, setMatchScore };
}