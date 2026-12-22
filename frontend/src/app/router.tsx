import { createBrowserRouter, Navigate } from "react-router-dom";

import LoginPage from "../features/auth/pages/LoginPage";
import RegisterPage from "../features/auth/pages/RegisterPage";

import DashboardPage from "../features/dashboard/DashboardPage";
import TodosPage from "../features/todos/pages/TodosPage";
import TrashPage from "../features/trash/TrashPage";

import ProtectedRoute from "../components/routes/ProtectedRoute";
import AppLayout from "../components/layout/AppLayout";

import AdminDashboardPage from "../features/admin/pages/AdminDashboardPage";
import AdminUsersPage from "../features/admin/pages/AdminUsersPage";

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
    element: <ProtectedRoute />,
    children: [
      {
        element: <AppLayout />,
        children: [
          {
            path: "/dashboard",
            element: <DashboardPage />,
          },
          {
            path: "/todos",
            element: <TodosPage />,
          },
          {
            path: "/trash",
            element: <TrashPage />,
          },
        ],
      },
    ],
  },
  {
    element: <ProtectedRoute allowedRoles={["ADMIN"]} />,
    children: [
      {
        element: <AppLayout />,
        children: [
          {
            path: "/admin",
            element: <AdminDashboardPage />,
          },
          {
            path: "/admin/users",
            element: <AdminUsersPage />,
          },
        ],
      },
    ],
  },
]);

export default router;
