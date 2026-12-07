// API FUNCTIONS FOR JOB APPLICATIONS
// One small function per endpoint of our C# ApplicationsController.
// The pages call these instead of writing fetch(...) themselves.
import { apiRequest } from './client';
import type { ApplicationInput, ApplicationStatus, JobApplication } from '../types';

// GET api/Applications -> all MY applications
export const getApplications = () => apiRequest<JobApplication[]>('/api/Applications');

// POST api/Applications -> create one, returns it with its new id
export const createApplication = (input: ApplicationInput) =>
  apiRequest<JobApplication>('/api/Applications', {
    method: 'POST',
    body: JSON.stringify(input),
  });

// PUT api/Applications/5 -> edit everything (no data comes back)
export const updateApplication = (id: number, input: ApplicationInput) =>
  apiRequest<void>(`/api/Applications/${id}`, {
    method: 'PUT',
    body: JSON.stringify(input),
  });

// PATCH api/Applications/5/status -> move a card to another column
export const updateStatus = (id: number, status: ApplicationStatus) =>
  apiRequest<void>(`/api/Applications/${id}/status`, {
    method: 'PATCH',
    body: JSON.stringify({ status }),
  });

// DELETE api/Applications/5
export const deleteApplication = (id: number) =>
  apiRequest<void>(`/api/Applications/${id}`, { method: 'DELETE' });