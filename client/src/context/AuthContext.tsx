import { createContext, useContext, useState, useEffect, ReactNode } from 'react';
import { UserInfo, LoginRequest, RegisterRequest } from '../types';
import * as api from '../api/client';

interface AuthContextType {
  user: UserInfo | null;
  isAuthenticated: boolean;
  isLoading: boolean;
  login: (data: LoginRequest) => Promise<void>;
  register: (data: RegisterRequest) => Promise<void>;
  logout: () => Promise<void>;
  error: string | null;
  clearError: () => void;
}

const AuthContext = createContext<AuthContextType | undefined>(undefined);

export function AuthProvider({ children }: { children: ReactNode }) {
  const [user, setUser] = useState<UserInfo | null>(null);
  const [isLoading, setIsLoading] = useState(true);
  const [error, setError] = useState<string | null>(null);

  useEffect(() => {
    const savedUser = localStorage.getItem('user');
    const token = localStorage.getItem('accessToken');

    if (savedUser && token) {
      try {
        setUser(JSON.parse(savedUser));
      } catch {
        localStorage.clear();
      }
    }
    setIsLoading(false);
  }, []);

  const extractErrorMessage = (err: any, fallback: string): string => {
    const data = err.response?.data;
    if (!data) {
      if (err.message === 'Network Error') return 'Unable to connect to the server. Is the API running?';
      return fallback;
    }
    // Our ErrorDto format: { message: "..." }
    if (data.message) return data.message;
    // ASP.NET validation format: { title: "...", errors: { field: [...] } }
    if (data.errors) {
      const allErrors = Object.values(data.errors).flat() as string[];
      if (allErrors.length > 0) return allErrors.join(' ');
    }
    // ASP.NET problem details: { title: "...", detail: "..." }
    if (data.detail) return data.detail;
    if (data.title) return data.title;
    return fallback;
  };

  const handleLogin = async (data: LoginRequest) => {
    setError(null);
    try {
      const response = await api.login(data);
      localStorage.setItem('accessToken', response.accessToken);
      localStorage.setItem('refreshToken', response.refreshToken);
      localStorage.setItem('user', JSON.stringify(response.user));
      setUser(response.user);
    } catch (err: any) {
      const message = extractErrorMessage(err, 'Login failed. Please try again.');
      setError(message);
      throw err;
    }
  };

  const handleRegister = async (data: RegisterRequest) => {
    setError(null);
    try {
      const response = await api.register(data);
      localStorage.setItem('accessToken', response.accessToken);
      localStorage.setItem('refreshToken', response.refreshToken);
      localStorage.setItem('user', JSON.stringify(response.user));
      setUser(response.user);
    } catch (err: any) {
      const message = extractErrorMessage(err, 'Registration failed. Please try again.');
      setError(message);
      throw err;
    }
  };

  const handleLogout = async () => {
    try {
      await api.logout();
    } catch {
      // Logout even if API call fails
    }
    localStorage.removeItem('accessToken');
    localStorage.removeItem('refreshToken');
    localStorage.removeItem('user');
    setUser(null);
  };

  const clearError = () => setError(null);

  return (
    <AuthContext.Provider
      value={{
        user,
        isAuthenticated: !!user,
        isLoading,
        login: handleLogin,
        register: handleRegister,
        logout: handleLogout,
        error,
        clearError,
      }}
    >
      {children}
    </AuthContext.Provider>
  );
}

export function useAuth() {
  const context = useContext(AuthContext);
  if (!context) {
    throw new Error('useAuth must be used within an AuthProvider');
  }
  return context;
}
