
import { createBrowserRouter, Navigate } from "react-router-dom";

function LoginPage() {
  return <h1>Login Page</h1>;
}

function RegisterPage() {
  return <h1>Register Page</h1>;
}

function DashboardPage() {
  return <h1>Dashboard Page</h1>;
}

function TodosPage() {
  return <h1>Todos Page</h1>;
}

function ProtectedRoute() {
  const token = localStorage.getItem("accessToken");

  if (!token) {
    return <Navigate to="/login" replace />;
  }

  return <DashboardPage />;
}

const router = createBrowserRouter([
  {
    path: "/",
    element: <Navigate to="/dashboard" replace />,
  },
  {
    path: "/login",
    element: <LoginPage />,
  },
  {
    path: "/register",
    element: <RegisterPage />,
  },
  {
    path: "/dashboard",
    element: <ProtectedRoute />,
  },
  {
    path: "/todos",
    element: <TodosPage />,
  },
]);

export default router;
