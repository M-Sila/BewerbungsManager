import { createContext, useContext, useEffect, useState, useCallback, type ReactNode } from "react";
import { setBaseUrl, setAuthTokenGetter, useLogin, useRegister, useLogout, useRefreshToken } from "@workspace/api-client-react";
import type { UserDto } from "@workspace/api-client-react";
import { useQueryClient } from "@tanstack/react-query";
import "../lib/api-config";

const BASE_PATH = import.meta.env.BASE_URL ?? "/";
const origin = window.location.origin;
const cleanBase = BASE_PATH.endsWith("/") ? BASE_PATH.slice(0, -1) : BASE_PATH;
setBaseUrl(`${origin}${cleanBase}`);

const ACCESS_TOKEN_KEY = "bm_access_token";
const REFRESH_TOKEN_KEY = "bm_refresh_token";

interface AuthContextValue {
  user: UserDto | null;
  isLoading: boolean;
  isAuthenticated: boolean;
  login: (email: string, password: string) => Promise<void>;
  register: (firstName: string, lastName: string, email: string, password: string) => Promise<void>;
  logout: () => Promise<void>;
  accessToken: string | null;
}

const AuthContext = createContext<AuthContextValue | null>(null);

export function AuthProvider({ children }: { children: ReactNode }) {
  const [user, setUser] = useState<UserDto | null>(null);
  const [accessToken, setAccessToken] = useState<string | null>(
    () => localStorage.getItem(ACCESS_TOKEN_KEY)
  );
  const [isLoading, setIsLoading] = useState(true);

  const queryClient = useQueryClient();
  const loginMutation = useLogin();
  const registerMutation = useRegister();
  const logoutMutation = useLogout();
  const refreshTokenMutation = useRefreshToken();

  const storeTokens = useCallback((access: string, refresh: string, userData: UserDto) => {
    localStorage.setItem(ACCESS_TOKEN_KEY, access);
    localStorage.setItem(REFRESH_TOKEN_KEY, refresh);
    setAccessToken(access);
    setUser(userData);
  }, []);

  const clearTokens = useCallback(() => {
    localStorage.removeItem(ACCESS_TOKEN_KEY);
    localStorage.removeItem(REFRESH_TOKEN_KEY);
    setAccessToken(null);
    setUser(null);
    queryClient.clear();
  }, [queryClient]);

  useEffect(() => {
    setAuthTokenGetter(() => localStorage.getItem(ACCESS_TOKEN_KEY));
  }, []);

  useEffect(() => {
    const storedRefresh = localStorage.getItem(REFRESH_TOKEN_KEY);
    const storedAccess = localStorage.getItem(ACCESS_TOKEN_KEY);

    if (!storedRefresh || !storedAccess) {
      setIsLoading(false);
      return;
    }

    refreshTokenMutation.mutate(
      { data: { refreshToken: storedRefresh } },
      {
        onSuccess: (data) => {
          if (data.accessToken && data.refreshToken && data.user) {
            storeTokens(data.accessToken, data.refreshToken, data.user);
          }
          setIsLoading(false);
        },
        onError: () => {
          clearTokens();
          setIsLoading(false);
        },
      }
    );
  }, []);

  const login = useCallback(async (email: string, password: string) => {
    const data = await loginMutation.mutateAsync({ data: { email, password } });
    if (data.accessToken && data.refreshToken && data.user) {
      storeTokens(data.accessToken, data.refreshToken, data.user);
    }
  }, [loginMutation, storeTokens]);

  const register = useCallback(async (firstName: string, lastName: string, email: string, password: string) => {
    const data = await registerMutation.mutateAsync({ data: { firstName, lastName, email, password } });
    if (data.accessToken && data.refreshToken && data.user) {
      storeTokens(data.accessToken, data.refreshToken, data.user);
    }
  }, [registerMutation, storeTokens]);

  const logout = useCallback(async () => {
    const refreshToken = localStorage.getItem(REFRESH_TOKEN_KEY);
    try {
      if (refreshToken) {
        await logoutMutation.mutateAsync({ data: { refreshToken } });
      }
    } finally {
      clearTokens();
    }
  }, [logoutMutation, clearTokens]);

  return (
    <AuthContext.Provider
      value={{
        user,
        isLoading,
        isAuthenticated: !!user && !!accessToken,
        login,
        register,
        logout,
        accessToken,
      }}
    >
      {children}
    </AuthContext.Provider>
  );
}

export function useAuth() {
  const ctx = useContext(AuthContext);
  if (!ctx) throw new Error("useAuth must be used inside AuthProvider");
  return ctx;
}
