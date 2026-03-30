import axios from 'axios';
import { Sport, SportEvent, BettingPick, TeamStats, LoginRequest, RegisterRequest, AuthResponse } from '../types';

const api = axios.create({
  baseURL: '/api',
  headers: {
    'Content-Type': 'application/json',
  },
});

// Attach JWT token to every request
api.interceptors.request.use((config) => {
  const token = localStorage.getItem('accessToken');
  if (token) {
    config.headers.Authorization = `Bearer ${token}`;
  }
  return config;
});

// Auto-refresh token on 401
api.interceptors.response.use(
  (response) => response,
  async (error) => {
    const originalRequest = error.config;

    if (error.response?.status === 401 && !originalRequest._retry) {
      originalRequest._retry = true;

      try {
        const accessToken = localStorage.getItem('accessToken');
        const refreshToken = localStorage.getItem('refreshToken');

        if (accessToken && refreshToken) {
          const response = await axios.post('/api/auth/refresh', {
            accessToken,
            refreshToken,
          });

          const { accessToken: newAccessToken, refreshToken: newRefreshToken } = response.data;
          localStorage.setItem('accessToken', newAccessToken);
          localStorage.setItem('refreshToken', newRefreshToken);

          originalRequest.headers.Authorization = `Bearer ${newAccessToken}`;
          return api(originalRequest);
        }
      } catch {
        localStorage.removeItem('accessToken');
        localStorage.removeItem('refreshToken');
        localStorage.removeItem('user');
        window.location.href = '/login';
      }
    }

    return Promise.reject(error);
  }
);

// Auth API
export async function login(data: LoginRequest): Promise<AuthResponse> {
  const response = await api.post<AuthResponse>('/auth/login', data);
  return response.data;
}

export async function register(data: RegisterRequest): Promise<AuthResponse> {
  const response = await api.post<AuthResponse>('/auth/register', data);
  return response.data;
}

export async function logout(): Promise<void> {
  await api.post('/auth/logout');
}

export async function getProfile(): Promise<AuthResponse['user']> {
  const response = await api.get('/auth/me');
  return response.data;
}

// Sports API
export async function getSports(): Promise<Sport[]> {
  const response = await api.get<Sport[]>('/sports');
  return response.data;
}

export async function getOdds(sport: string): Promise<SportEvent[]> {
  const response = await api.get<SportEvent[]>(`/sports/${sport}/odds`);
  return response.data;
}

export async function getPicks(sport: string): Promise<BettingPick[]> {
  const response = await api.get<BettingPick[]>(`/sports/${sport}/picks`);
  return response.data;
}

export async function getTeamStats(teamName: string): Promise<TeamStats> {
  const response = await api.get<TeamStats>(`/stats/${encodeURIComponent(teamName)}`);
  return response.data;
}

export default api;
