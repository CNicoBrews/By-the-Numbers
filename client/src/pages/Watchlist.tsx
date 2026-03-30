import { Link } from 'react-router-dom';
import { useWatchlist } from '../context/WatchlistContext';
import PickCard from '../components/PickCard';

export default function Watchlist() {
  const { watchlist, removeFromWatchlist, clearWatchlist } = useWatchlist();

  // Group watchlist items by sport
  const grouped = watchlist.reduce<Record<string, typeof watchlist>>((acc, item) => {
    const sport = item.pick.sport || 'Unknown';
    if (!acc[sport]) acc[sport] = [];
    acc[sport].push(item);
    return acc;
  }, {});

  const sportTitle = (key: string) =>
    key.replace(/_/g, ' ').replace(/\b\w/g, (c) => c.toUpperCase());

  return (
    <div className="page-container">
      <div className="page-header">
        <h1>Watchlist</h1>
        <p className="page-subtitle">
          {watchlist.length === 0
            ? 'Games you save will appear here'
            : `${watchlist.length} game${watchlist.length !== 1 ? 's' : ''} saved`}
        </p>
      </div>

      {watchlist.length > 0 && (
        <div className="watchlist-actions">
          <button className="btn btn-outline btn-sm" onClick={clearWatchlist}>
            Clear All
          </button>
        </div>
      )}

      {watchlist.length === 0 ? (
        <div className="empty-state">
          <div className="empty-icon">
            <svg width="64" height="64" viewBox="0 0 24 24" fill="none" stroke="currentColor" strokeWidth="1.5">
              <path d="M19 21l-7-5-7 5V5a2 2 0 0 1 2-2h10a2 2 0 0 1 2 2z" />
            </svg>
          </div>
          <h2>No Saved Games</h2>
          <p>Browse sports and add games to your watchlist to track them here.</p>
          <Link to="/" className="btn btn-primary">Browse Sports</Link>
        </div>
      ) : (
        <div className="watchlist-groups">
          {Object.entries(grouped).map(([sport, items]) => (
            <div key={sport} className="watchlist-group">
              <h2 className="watchlist-group-title">{sportTitle(sport)}</h2>
              <div className="picks-list">
                {items.map((item) => (
                  <div key={item.id} className="watchlist-item">
                    <PickCard pick={item.pick} />
                    <div className="watchlist-item-actions">
                      <button
                        className="btn btn-outline btn-sm btn-danger-outline"
                        onClick={() => removeFromWatchlist(item.id)}
                      >
                        <svg width="14" height="14" viewBox="0 0 24 24" fill="none" stroke="currentColor" strokeWidth="2">
                          <path d="M19 21l-7-5-7 5V5a2 2 0 0 1 2-2h10a2 2 0 0 1 2 2z" />
                        </svg>
                        Remove
                      </button>
                      <span className="watchlist-added-date">
                        Added {new Date(item.addedAt).toLocaleDateString('en-US', { month: 'short', day: 'numeric' })}
                      </span>
                    </div>
                  </div>
                ))}
              </div>
            </div>
          ))}
        </div>
      )}
    </div>
  );
}
