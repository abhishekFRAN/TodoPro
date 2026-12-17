import { createContext, useContext, useState, type ReactNode } from "react";

import type { AuthResponse } from "../types/auth.types";

interface AuthContextType {
  user: AuthResponse | null;
  isAuthenticated: boolean;
  login: (authData: AuthResponse) => void;
  logout: () => void;
}

const AuthContext = createContext<AuthContextType | undefined>(undefined);

function getStoredUser(): AuthResponse | null {
  const storedUser = localStorage.getItem("authUser");

  if (!storedUser) {
    return null;
  }

  try {
    return JSON.parse(storedUser) as AuthResponse;
  } catch {
    localStorage.removeItem("authUser");
    localStorage.removeItem("accessToken");
    return null;
  }
}

interface AuthProviderProps {
  children: ReactNode;
}

export function AuthProvider({ children }: AuthProviderProps) {
  const [user, setUser] = useState<AuthResponse | null>(getStoredUser);

  const login = (authData: AuthResponse) => {
    localStorage.setItem("accessToken", authData.accessToken);
    localStorage.setItem("authUser", JSON.stringify(authData));

    setUser(authData);
  };

  const logout = () => {
    localStorage.removeItem("accessToken");
    localStorage.removeItem("authUser");

    setUser(null);
  };

  const value: AuthContextType = {
    user,
    isAuthenticated: Boolean(user && localStorage.getItem("accessToken")),
    login,
    logout,
  };

  return <AuthContext.Provider value={value}>{children}</AuthContext.Provider>;
}

export function useAuth() {
  const context = useContext(AuthContext);

  if (!context) {
    throw new Error("useAuth must be used inside AuthProvider.");
  }

  return context;
}
