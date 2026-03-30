import { useEffect, useState } from 'react';
import { useParams, Link } from 'react-router-dom';
import { BettingPick } from '../types';
import { getPicks } from '../api/client';
import PickCard from '../components/PickCard';

export default function Picks() {
  const { sport } = useParams<{ sport: string }>();
  const [picks, setPicks] = useState<BettingPick[]>([]);
  const [loading, setLoading] = useState(true);
  const [error, setError] = useState<string | null>(null);

  useEffect(() => {
    if (!sport) return;

    let cancelled = false;

    async function fetchPicks() {
      try {
        setLoading(true);
        setError(null);
        const data = await getPicks(sport!);
        if (!cancelled) {
          setPicks(data);
        }
      } catch (err) {
        if (!cancelled) {
          setError(
            err instanceof Error ? err.message : 'Failed to load picks'
          );
        }
      } finally {
        if (!cancelled) {
          setLoading(false);
        }
      }
    }

    fetchPicks();
    return () => {
      cancelled = true;
    };
  }, [sport]);

  const sportTitle = sport
    ? sport.replace(/_/g, ' ').replace(/\b\w/g, (c) => c.toUpperCase())
    : '';

  if (loading) {
    return (
      <div className="page-container">
        <div className="loading-state">
          <div className="spinner" />
          <p>Analyzing odds and generating picks...</p>
        </div>
      </div>
    );
  }

  if (error) {
    return (
      <div className="page-container">
        <div className="page-header">
          <Link to="/" className="back-link">
            <svg width="20" height="20" viewBox="0 0 24 24" fill="none" stroke="currentColor" strokeWidth="2">
              <path d="M19 12H5M12 19l-7-7 7-7" />
            </svg>
            Back to Dashboard
          </Link>
        </div>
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
        <Link to="/" className="back-link">
          <svg width="20" height="20" viewBox="0 0 24 24" fill="none" stroke="currentColor" strokeWidth="2">
            <path d="M19 12H5M12 19l-7-7 7-7" />
          </svg>
          Back to Dashboard
        </Link>
        <h1>{sportTitle} Picks</h1>
        <p className="page-subtitle">
          {picks.length} pick{picks.length !== 1 ? 's' : ''} available
        </p>
      </div>

      {picks.length === 0 ? (
        <div className="empty-state">
          <h2>No Picks Available</h2>
          <p>There are no picks for this sport right now. Check back closer to game time.</p>
          <Link to="/" className="btn btn-primary">Back to Dashboard</Link>
        </div>
      ) : (
        <div className="picks-list">
          {picks.map((pick, index) => (
            <PickCard key={`${pick.homeTeam}-${pick.awayTeam}-${index}`} pick={pick} />
          ))}
        </div>
      )}
    </div>
  );
}
