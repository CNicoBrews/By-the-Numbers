import { createContext, useContext, useState, useEffect, ReactNode } from 'react';
import { BettingPick } from '../types';

interface WatchlistItem {
  id: string;
  pick: BettingPick;
  addedAt: string;
}

interface WatchlistContextType {
  watchlist: WatchlistItem[];
  addToWatchlist: (pick: BettingPick) => void;
  removeFromWatchlist: (id: string) => void;
  isInWatchlist: (pick: BettingPick) => boolean;
  getWatchlistId: (pick: BettingPick) => string;
  clearWatchlist: () => void;
}

const WatchlistContext = createContext<WatchlistContextType | undefined>(undefined);

function generatePickId(pick: BettingPick): string {
  return `${pick.sport}-${pick.homeTeam}-${pick.awayTeam}-${pick.commenceTime}`;
}

export function WatchlistProvider({ children }: { children: ReactNode }) {
  const [watchlist, setWatchlist] = useState<WatchlistItem[]>(() => {
    try {
      const stored = localStorage.getItem('watchlist');
      return stored ? JSON.parse(stored) : [];
    } catch {
      return [];
    }
  });

  useEffect(() => {
    localStorage.setItem('watchlist', JSON.stringify(watchlist));
  }, [watchlist]);

  const addToWatchlist = (pick: BettingPick) => {
    const id = generatePickId(pick);
    if (watchlist.some((item) => item.id === id)) return;

    setWatchlist((prev) => [
      ...prev,
      { id, pick, addedAt: new Date().toISOString() },
    ]);
  };

  const removeFromWatchlist = (id: string) => {
    setWatchlist((prev) => prev.filter((item) => item.id !== id));
  };

  const isInWatchlist = (pick: BettingPick): boolean => {
    const id = generatePickId(pick);
    return watchlist.some((item) => item.id === id);
  };

  const getWatchlistId = (pick: BettingPick): string => {
    return generatePickId(pick);
  };

  const clearWatchlist = () => {
    setWatchlist([]);
  };

  return (
    <WatchlistContext.Provider
      value={{ watchlist, addToWatchlist, removeFromWatchlist, isInWatchlist, getWatchlistId, clearWatchlist }}
    >
      {children}
    </WatchlistContext.Provider>
  );
}

export function useWatchlist() {
  const context = useContext(WatchlistContext);
  if (!context) {
    throw new Error('useWatchlist must be used within a WatchlistProvider');
  }
  return context;
}
