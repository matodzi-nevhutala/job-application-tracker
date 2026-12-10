// THE APP AND ITS ROUTES
// "Routing" decides which page to show for which address in the browser.
import type { ReactNode } from 'react';
import { BrowserRouter, Navigate, Route, Routes } from 'react-router-dom';
import { AuthProvider } from './auth/AuthProvider';
import { useAuth } from './auth/useAuth';
import AppLayout from './components/AppLayout';
import ApplicationsPage from './pages/ApplicationsPage';
import BoardPage from './pages/BoardPage';
import CvPage from './pages/CvPage';
import InsightsPage from './pages/InsightsPage';
import LoginPage from './pages/LoginPage';

// A "guard": if you are not logged in, you get sent to the login page.
function ProtectedRoute({ children }: { children: ReactNode }) {
  const { user } = useAuth();
  return user ? <>{children}</> : <Navigate to="/login" replace />;
}

export default function App() {
  return (
    <BrowserRouter>
      <AuthProvider>
        <Routes>
          <Route path="/login" element={<LoginPage />} />

          {/* These pages share the navigation bar from AppLayout, and all need a login. */}
          <Route
            element={
              <ProtectedRoute>
                <AppLayout />
              </ProtectedRoute>
            }
          >
            <Route path="/" element={<ApplicationsPage />} />
            <Route path="/board" element={<BoardPage />} />
            <Route path="/insights" element={<InsightsPage />} />
            <Route path="/cv" element={<CvPage />} />
          </Route>

          {/* Any other address goes back to "/" */}
          <Route path="*" element={<Navigate to="/" replace />} />
        </Routes>
      </AuthProvider>
    </BrowserRouter>
  );
}