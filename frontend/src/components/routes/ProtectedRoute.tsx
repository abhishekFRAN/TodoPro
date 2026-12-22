import { Navigate, Outlet } from "react-router-dom";
import { Spin } from "antd";

import { useAuth } from "../../features/auth/context/AuthContext";

interface ProtectedRouteProps {
  allowedRoles?: ("USER" | "ADMIN")[];
}

export default function ProtectedRoute({ allowedRoles }: ProtectedRouteProps) {
  const { isAuthenticated, isLoading, user } = useAuth();

  if (isLoading) {
    return (
      <div
        style={{
          minHeight: "100vh",
          display: "grid",
          placeItems: "center",
        }}
      >
        <Spin size="large" />
      </div>
    );
  }

  if (!isAuthenticated) {
    return <Navigate to="/login" replace />;
  }

  if (allowedRoles && !allowedRoles.includes(user!.role)) {
    return <Navigate to="/dashboard" replace />;
  }

  return <Outlet />;
}
