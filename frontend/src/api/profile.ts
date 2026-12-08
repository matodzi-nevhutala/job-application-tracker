// API FUNCTIONS FOR THE USER'S PROFILE (for now: the master CV)
import { apiRequest } from './client';

// Matches CvResponse.cs. cvText is null until the user saves a CV.
export interface CvResponse {
  cvText: string | null;
}

// GET api/Profile/cv
export const getCv = () => apiRequest<CvResponse>('/api/Profile/cv');

// PUT api/Profile/cv (no data comes back)
export const saveCv = (cvText: string) =>
  apiRequest<void>('/api/Profile/cv', {
    method: 'PUT',
    body: JSON.stringify({ cvText }),
  });