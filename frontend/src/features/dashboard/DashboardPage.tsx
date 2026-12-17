import { Button, Card, Typography } from "antd";
import { useNavigate } from "react-router-dom";
import { useAuth } from "../auth/context/AuthContext";

const { Title, Text } = Typography;

export default function DashboardPage() {
  const { user, logout } = useAuth();
  const navigate = useNavigate();

  const handleLogout = () => {
    logout();
    navigate("/login", { replace: true });
  };

  return (
    <div style={{ padding: 32 }}>
      <Card>
        <Title level={2}>Welcome to TodoPro</Title>

        <Text>Hello, {user?.name}. You are successfully authenticated.</Text>

        <br />
        <br />

        <Button type="primary" onClick={() => navigate("/todos")}>
          View Todos
        </Button>

        <Button danger style={{ marginLeft: 12 }} onClick={handleLogout}>
          Logout
        </Button>
      </Card>
    </div>
  );
}
