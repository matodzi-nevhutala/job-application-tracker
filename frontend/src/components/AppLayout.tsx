// THE APP SHELL: the navigation bar at the top of every page after login.
// <Outlet /> is the spot where the current page is drawn.
import { NavLink, Outlet } from 'react-router-dom';
import { useAuth } from '../auth/useAuth';

// NavLink gives us "isActive", so the page you are on can be highlighted.
const linkClass = ({ isActive }: { isActive: boolean }) => (isActive ? 'nav-item active' : 'nav-item');

export default function AppLayout() {
  const { user, logout } = useAuth();

  return (
    <div className="app-shell">
      <header className="nav">
        <div className="nav-left">
          <span className="logo">
            Job<span>Tracker</span>
          </span>
          <nav className="nav-links">
            {/* "end" means: only highlight "Applications" on exactly "/", not on every page */}
            <NavLink to="/" end className={linkClass}>
              Applications
            </NavLink>
            <NavLink to="/board" className={linkClass}>
              Board
            </NavLink>
            <NavLink to="/insights" className={linkClass}>
              Insights
            </NavLink>
            <NavLink to="/cv" className={linkClass}>
              My CV
            </NavLink>
          </nav>
        </div>

        <div className="nav-right">
          <span className="nav-user">{user?.fullName}</span>
          <button type="button" onClick={logout}>
            Log out
          </button>
        </div>
      </header>

      <Outlet />
    </div>
  );
}