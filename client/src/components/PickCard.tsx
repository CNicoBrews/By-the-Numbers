import { BettingPick } from '../types';
import { useWatchlist } from '../context/WatchlistContext';
import ConfidenceMeter from './ConfidenceMeter';

interface PickCardProps {
  pick: BettingPick;
  showWatchlistButton?: boolean;
}

export default function PickCard({ pick, showWatchlistButton = true }: PickCardProps) {
  const { addToWatchlist, removeFromWatchlist, isInWatchlist, getWatchlistId } = useWatchlist();
  const saved = isInWatchlist(pick);

  const gameTime = new Date(pick.commenceTime);
  const formattedDate = gameTime.toLocaleDateString('en-US', {
    weekday: 'short',
    month: 'short',
    day: 'numeric',
  });
  const formattedTime = gameTime.toLocaleTimeString('en-US', {
    hour: 'numeric',
    minute: '2-digit',
  });

  const handleWatchlistToggle = () => {
    if (saved) {
      removeFromWatchlist(getWatchlistId(pick));
    } else {
      addToWatchlist(pick);
    }
  };

  return (
    <div className="pick-card">
      <div className="pick-card-header">
        <div className="pick-matchup">
          <span className="team away-team">{pick.awayTeam}</span>
          <span className="vs-badge">VS</span>
          <span className="team home-team">{pick.homeTeam}</span>
        </div>
        <div className="pick-header-right">
          <div className="pick-time">
            <span className="pick-date">{formattedDate}</span>
            <span className="pick-clock">{formattedTime}</span>
          </div>
          {showWatchlistButton && (
            <button
              className={`watchlist-toggle ${saved ? 'saved' : ''}`}
              onClick={handleWatchlistToggle}
              title={saved ? 'Remove from Watchlist' : 'Add to Watchlist'}
            >
              <svg width="18" height="18" viewBox="0 0 24 24" fill={saved ? 'currentColor' : 'none'} stroke="currentColor" strokeWidth="2">
                <path d="M19 21l-7-5-7 5V5a2 2 0 0 1 2-2h10a2 2 0 0 1 2 2z" />
              </svg>
            </button>
          )}
        </div>
      </div>

      <div className="pick-card-body">
        <div className="recommended-pick">
          <span className="pick-label">Recommended Pick</span>
          <div className="pick-highlight">
            <span className="pick-name">{pick.recommendedPick}</span>
          </div>
        </div>

        <ConfidenceMeter score={pick.confidenceScore} />

        <div className="pick-reasoning">
          <h4>Analysis</h4>
          <p>{pick.reasoning}</p>
        </div>

        {pick.factors.length > 0 && (
          <div className="pick-factors">
            <h4>Key Factors</h4>
            <ul>
              {pick.factors.map((factor, index) => (
                <li key={index}>{factor}</li>
              ))}
            </ul>
          </div>
        )}
      </div>
    </div>
  );
}
