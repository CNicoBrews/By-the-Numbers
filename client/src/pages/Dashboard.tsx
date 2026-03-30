import { useEffect, useState } from 'react';
import { Link } from 'react-router-dom';
import { Sport } from '../types';
import { getSports } from '../api/client';

export default function Dashboard() {
  const [sports, setSports] = useState<Sport[]>([]);
  const [loading, setLoading] = useState(true);
  const [error, setError] = useState<string | null>(null);

  useEffect(() => {
    let cancelled = false;

    async function fetchSports() {
      try {
        setLoading(true);
        setError(null);
        const data = await getSports();
        if (!cancelled) {
          setSports(data);
        }
      } catch (err) {
        if (!cancelled) {
          setError(
            err instanceof Error ? err.message : 'Failed to load sports'
          );
        }
      } finally {
        if (!cancelled) {
          setLoading(false);
        }
      }
    }

    fetchSports();
    return () => {
      cancelled = true;
    };
  }, []);

  if (loading) {
    return (
      <div className="page-container">
        <div className="loading-state">
          <div className="spinner" />
          <p>Loading sports...</p>
        </div>
      </div>
    );
  }

  if (error) {
    return (
      <div className="page-container">
        <div className="error-state">
          <h2>Something went wrong</h2>
          <p>{error}</p>
          <button className="btn btn-primary" onClick={() => window.location.reload()}>
            Try Again
          </button>
        </div>
      </div>
    );
  }

  return (
    <div className="page-container">
      <div className="page-header">
        <h1>Dashboard</h1>
        <p className="page-subtitle">Select a sport to view AI-powered betting picks</p>
      </div>

      <div className="sports-grid">
        {sports.filter((s) => s.active).map((sport) => (
          <Link to={`/picks/${sport.key}`} key={sport.key} className="sport-card">
            <div className="sport-card-content">
              <h3 className="sport-title">{sport.title}</h3>
              <p className="sport-description">{sport.group}</p>
              <span className="sport-cta">
                View Picks
                <svg width="16" height="16" viewBox="0 0 24 24" fill="none" stroke="currentColor" strokeWidth="2">
                  <path d="M5 12h14M12 5l7 7-7 7" />
                </svg>
              </span>
            </div>
          </Link>
        ))}
      </div>

      {sports.filter((s) => s.active).length === 0 && (
        <div className="empty-state">
          <h2>No Active Sports</h2>
          <p>There are no active sports available at the moment. Check back later.</p>
        </div>
      )}
    </div>
  );
}
