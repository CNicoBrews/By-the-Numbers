export interface Outcome {
  name: string;
  price: number;
  point?: number;
}

export interface Market {
  key: string;
  lastUpdate: string;
  outcomes: Outcome[];
}

export interface Bookmaker {
  key: string;
  title: string;
  lastUpdate: string;
  markets: Market[];
}

export interface SportEvent {
  id: string;
  sportKey: string;
  sportTitle: string;
  commenceTime: string;
  homeTeam: string;
  awayTeam: string;
  bookmakers: Bookmaker[];
}

export interface TeamStats {
  teamName: string;
  gamesPlayed: number;
  wins: number;
  losses: number;
  winPercentage: number;
  pointsPerGame: number;
  pointsAllowedPerGame: number;
  homeWins: number;
  homeLosses: number;
  homeWinPercentage: number;
  awayWins: number;
  awayLosses: number;
  awayWinPercentage: number;
}

export interface BettingPick {
  sport: string;
  homeTeam: string;
  awayTeam: string;
  commenceTime: string;
  recommendedPick: string;
  confidenceScore: number;
  reasoning: string;
  factors: string[];
}

export interface Sport {
  key: string;
  group: string;
  title: string;
  active: boolean;
}

export interface LoginRequest {
  email: string;
  password: string;
}

export interface RegisterRequest {
  email: string;
  password: string;
  firstName: string;
  lastName: string;
}

export interface AuthResponse {
  accessToken: string;
  refreshToken: string;
  expiresAt: string;
  user: UserInfo;
}

export interface UserInfo {
  id: string;
  email: string;
  firstName: string;
  lastName: string;
}
