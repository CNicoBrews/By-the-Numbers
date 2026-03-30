import { useState, useEffect, useRef } from 'react';
import { Link, useLocation, useNavigate } from 'react-router-dom';
import { useAuth } from '../context/AuthContext';
import { useWatchlist } from '../context/WatchlistContext';
import { Sport } from '../types';
import { getSports } from '../api/client';

export default function Navbar() {
  const [menuOpen, setMenuOpen] = useState(false);
  const [sportsOpen, setSportsOpen] = useState(false);
  const [sports, setSports] = useState<Sport[]>([]);
  const [sportsLoaded, setSportsLoaded] = useState(false);
  const location = useLocation();
  const navigate = useNavigate();
  const { user, isAuthenticated, logout } = useAuth();
  const { watchlist } = useWatchlist();
  const dropdownRef = useRef<HTMLDivElement>(null);

  const isActive = (path: string) => location.pathname === path;
  const isSportsActive = location.pathname.startsWith('/picks/') || location.pathname === '/stats';

  // Load sports when dropdown opens for the first time
  useEffect(() => {
    if (sportsOpen && !sportsLoaded && isAuthenticated) {
      getSports()
        .then((data) => {
          setSports(data.filter((s) => s.active));
          setSportsLoaded(true);
        })
        .catch(() => {
          setSportsLoaded(true);
        });
    }
  }, [sportsOpen, sportsLoaded, isAuthenticated]);

  // Close dropdown when clicking outside
  useEffect(() => {
    function handleClickOutside(e: MouseEvent) {
      if (dropdownRef.current && !dropdownRef.current.contains(e.target as Node)) {
        setSportsOpen(false);
      }
    }
    document.addEventListener('mousedown', handleClickOutside);
    return () => document.removeEventListener('mousedown', handleClickOutside);
  }, []);

  // Close dropdown on route change
  useEffect(() => {
    setSportsOpen(false);
    setMenuOpen(false);
  }, [location.pathname]);

  const handleLogout = async () => {
    await logout();
    setMenuOpen(false);
    navigate('/login');
  };

  const handleSportClick = (sportKey: string) => {
    setSportsOpen(false);
    setMenuOpen(false);
    navigate(`/picks/${sportKey}`);
  };

  return (
    <nav className="navbar">
      <div className="navbar-container">
        <Link to="/" className="navbar-brand" onClick={() => setMenuOpen(false)}>
          <span className="brand-icon">BTN</span>
          <span className="brand-text">By the Numbers</span>
        </Link>

        <button
          className={`hamburger ${menuOpen ? 'open' : ''}`}
          onClick={() => setMenuOpen(!menuOpen)}
          aria-label="Toggle navigation menu"
        >
          <span className="hamburger-line" />
          <span className="hamburger-line" />
          <span className="hamburger-line" />
        </button>

        <div className={`nav-links ${menuOpen ? 'open' : ''}`}>
          {isAuthenticated ? (
            <>
              <Link
                to="/"
                className={`nav-link ${isActive('/') ? 'active' : ''}`}
                onClick={() => setMenuOpen(false)}
              >
                Dashboard
              </Link>

              {/* Sports Dropdown */}
              <div className="nav-dropdown" ref={dropdownRef}>
                <button
                  className={`nav-link nav-dropdown-toggle ${isSportsActive ? 'active' : ''}`}
                  onClick={() => setSportsOpen(!sportsOpen)}
                >
                  Sports
                  <svg
                    className={`dropdown-arrow ${sportsOpen ? 'open' : ''}`}
                    width="12"
                    height="12"
                    viewBox="0 0 24 24"
                    fill="none"
                    stroke="currentColor"
                    strokeWidth="2.5"
                  >
                    <path d="M6 9l6 6 6-6" />
                  </svg>
                </button>

                {sportsOpen && (
                  <div className="nav-dropdown-menu">
                    <div className="dropdown-header">Select a Sport</div>
                    {!sportsLoaded ? (
                      <div className="dropdown-loading">
                        <div className="spinner-sm" />
                        <span>Loading...</span>
                      </div>
                    ) : sports.length === 0 ? (
                      <div className="dropdown-empty">No active sports</div>
                    ) : (
                      sports.map((sport) => (
                        <button
                          key={sport.key}
                          className={`dropdown-item ${location.pathname === `/picks/${sport.key}` ? 'active' : ''}`}
                          onClick={() => handleSportClick(sport.key)}
                        >
                          <span className="dropdown-item-title">{sport.title}</span>
                          <span className="dropdown-item-group">{sport.group}</span>
                        </button>
                      ))
                    )}
                    <div className="dropdown-divider" />
                    <Link
                      to="/stats"
                      className={`dropdown-item dropdown-item-link ${isActive('/stats') ? 'active' : ''}`}
                      onClick={() => { setSportsOpen(false); setMenuOpen(false); }}
                    >
                      <svg width="16" height="16" viewBox="0 0 24 24" fill="none" stroke="currentColor" strokeWidth="2">
                        <path d="M18 20V10M12 20V4M6 20v-6" />
                      </svg>
                      <span className="dropdown-item-title">Team Stats Lookup</span>
                    </Link>
                  </div>
                )}
              </div>

              {/* Watchlist */}
              <Link
                to="/watchlist"
                className={`nav-link nav-watchlist ${isActive('/watchlist') ? 'active' : ''}`}
                onClick={() => setMenuOpen(false)}
              >
                Watchlist
                {watchlist.length > 0 && (
                  <span className="watchlist-badge">{watchlist.length}</span>
                )}
              </Link>

              <div className="nav-user">
                <span className="nav-user-name">
                  {user?.firstName} {user?.lastName}
                </span>
                <button onClick={handleLogout} className="nav-link nav-logout">
                  Logout
                </button>
              </div>
            </>
          ) : (
            <>
              <Link
                to="/login"
                className={`nav-link ${isActive('/login') ? 'active' : ''}`}
                onClick={() => setMenuOpen(false)}
              >
                Sign In
              </Link>
              <Link
                to="/register"
                className="btn btn-primary btn-sm"
                onClick={() => setMenuOpen(false)}
              >
                Get Started
              </Link>
            </>
          )}
        </div>
      </div>
    </nav>
  );
}
