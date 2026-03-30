import { useState } from 'react';
import { TeamStats } from '../types';
import { getTeamStats } from '../api/client';

export default function Stats() {
  const [query, setQuery] = useState('');
  const [stats, setStats] = useState<TeamStats | null>(null);
  const [loading, setLoading] = useState(false);
  const [error, setError] = useState<string | null>(null);
  const [searched, setSearched] = useState(false);

  async function handleSearch(e: React.FormEvent) {
    e.preventDefault();
    const trimmed = query.trim();
    if (!trimmed) return;

    try {
      setLoading(true);
      setError(null);
      setSearched(true);
      const data = await getTeamStats(trimmed);
      setStats(data);
    } catch (err) {
      setStats(null);
      setError(
        err instanceof Error ? err.message : 'Failed to fetch team stats'
      );
    } finally {
      setLoading(false);
    }
  }

  return (
    <div className="page-container">
      <div className="page-header">
        <h1>Team Stats</h1>
        <p className="page-subtitle">Look up detailed statistics for any team</p>
      </div>

      <form className="search-form" onSubmit={handleSearch}>
        <div className="search-input-wrapper">
          <svg className="search-icon" width="20" height="20" viewBox="0 0 24 24" fill="none" stroke="currentColor" strokeWidth="2">
            <circle cx="11" cy="11" r="8" />
            <path d="M21 21l-4.35-4.35" />
          </svg>
          <input
            type="text"
            className="search-input"
            placeholder="Enter team name (e.g., Los Angeles Lakers)"
            value={query}
            onChange={(e) => setQuery(e.target.value)}
          />
        </div>
        <button type="submit" className="btn btn-primary" disabled={loading || !query.trim()}>
          {loading ? 'Searching...' : 'Search'}
        </button>
      </form>

      {loading && (
        <div className="loading-state">
          <div className="spinner" />
          <p>Looking up team stats...</p>
        </div>
      )}

      {error && searched && !loading && (
        <div className="error-state">
          <h2>No Results Found</h2>
          <p>{error}</p>
        </div>
      )}

      {stats && !loading && (
        <div className="stats-card">
          <h2 className="stats-team-name">{stats.teamName}</h2>

          <div className="stats-grid">
            <div className="stat-item">
              <span className="stat-label">Games Played</span>
              <span className="stat-value">{stats.gamesPlayed}</span>
            </div>
            <div className="stat-item">
              <span className="stat-label">Record</span>
              <span className="stat-value">{stats.wins}-{stats.losses}</span>
            </div>
            <div className="stat-item">
              <span className="stat-label">Win %</span>
              <span className="stat-value">{(stats.winPercentage * 100).toFixed(1)}%</span>
            </div>
            <div className="stat-item">
              <span className="stat-label">Points Per Game</span>
              <span className="stat-value">{stats.pointsPerGame.toFixed(1)}</span>
            </div>
            <div className="stat-item">
              <span className="stat-label">Points Allowed</span>
              <span className="stat-value">{stats.pointsAllowedPerGame.toFixed(1)}</span>
            </div>
            <div className="stat-item">
              <span className="stat-label">Point Diff</span>
              <span className="stat-value">{(stats.pointsPerGame - stats.pointsAllowedPerGame) > 0 ? '+' : ''}{(stats.pointsPerGame - stats.pointsAllowedPerGame).toFixed(1)}</span>
            </div>
          </div>

          <h3 className="stats-section-title">Home Record</h3>
          <div className="stats-grid">
            <div className="stat-item">
              <span className="stat-label">Home Record</span>
              <span className="stat-value">{stats.homeWins}-{stats.homeLosses}</span>
            </div>
            <div className="stat-item">
              <span className="stat-label">Home Win %</span>
              <span className="stat-value">{(stats.homeWinPercentage * 100).toFixed(1)}%</span>
            </div>
          </div>

          <h3 className="stats-section-title">Away Record</h3>
          <div className="stats-grid">
            <div className="stat-item">
              <span className="stat-label">Away Record</span>
              <span className="stat-value">{stats.awayWins}-{stats.awayLosses}</span>
            </div>
            <div className="stat-item">
              <span className="stat-label">Away Win %</span>
              <span className="stat-value">{(stats.awayWinPercentage * 100).toFixed(1)}%</span>
            </div>
          </div>
        </div>
      )}

      {!stats && !loading && !error && searched && (
        <div className="empty-state">
          <h2>No Stats Found</h2>
          <p>We could not find stats for that team. Try a different team name.</p>
        </div>
      )}
    </div>
  );
}
