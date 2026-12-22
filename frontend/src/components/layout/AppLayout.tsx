import { useState } from "react";
import { Layout, Menu, Button, Avatar, Dropdown, Typography, Grid } from "antd";

import {
  DashboardOutlined,
  UnorderedListOutlined,
  DeleteOutlined,
  UserOutlined,
  LogoutOutlined,
  MenuFoldOutlined,
  MenuUnfoldOutlined,
} from "@ant-design/icons";

import { Outlet, useLocation, useNavigate } from "react-router-dom";
import { useAuth } from "../../features/auth/context/AuthContext";

const { Header, Sider, Content } = Layout;
const { Text } = Typography;

export default function AppLayout() {
  const [collapsed, setCollapsed] = useState(false);

  const navigate = useNavigate();
  const location = useLocation();
  const { user, logout } = useAuth();

  const screens = Grid.useBreakpoint();
  const isMobile = !screens.md;

  const menuItems = [
    {
      key: "/dashboard",
      icon: <DashboardOutlined />,
      label: "Dashboard",
    },
    {
      key: "/todos",
      icon: <UnorderedListOutlined />,
      label: "My Todos",
    },
    {
      key: "/trash",
      icon: <DeleteOutlined />,
      label: "Trash",
    },

    ...(user?.role === "ADMIN"
      ? [
          {
            key: "/admin",
            icon: <UserOutlined />,
            label: "Admin Dashboard",
          },
          {
            key: "/admin/users",
            icon: <UserOutlined />,
            label: "Manage Users",
          },
        ]
      : []),
  ];
  const handleLogout = async () => {
    await logout();

    navigate("/login", { replace: true });
  };

  const userMenuItems = [
    {
      key: "logout",
      icon: <LogoutOutlined />,
      label: "Logout",
      onClick: handleLogout,
    },
  ];

  return (
    <Layout style={{ minHeight: "100vh" }}>
      <Sider
        theme="light"
        collapsible
        collapsed={collapsed}
        trigger={null}
        breakpoint="md"
        onBreakpoint={(broken) => setCollapsed(broken)}
        width={240}
      >
        <div className="app-logo">{collapsed ? "TP" : "TodoPro"}</div>

        <Menu
          mode="inline"
          selectedKeys={[location.pathname]}
          items={menuItems}
          onClick={({ key }) => navigate(key)}
        />
      </Sider>

      <Layout>
        <Header className="app-header">
          <Button
            type="text"
            icon={collapsed ? <MenuUnfoldOutlined /> : <MenuFoldOutlined />}
            onClick={() => setCollapsed(!collapsed)}
          />

          <div className="header-user">
            {!isMobile && <Text strong>{user?.name}</Text>}

            <Dropdown menu={{ items: userMenuItems }} placement="bottomRight">
              <Avatar icon={<UserOutlined />} style={{ cursor: "pointer" }} />
            </Dropdown>
          </div>
        </Header>

        <Content className="app-content">
          <Outlet />
        </Content>
      </Layout>
    </Layout>
  );
}
