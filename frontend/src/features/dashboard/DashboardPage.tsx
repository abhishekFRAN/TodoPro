import { Card, Col, Row, Typography, Button, Statistic, Space } from "antd";
import {
  CheckCircleOutlined,
  UnorderedListOutlined,
  PlusOutlined,
} from "@ant-design/icons";
import { useNavigate } from "react-router-dom";
import { useAuth } from "../auth/context/AuthContext";
import { useTodos } from "../todos/hooks/useTodos";

const { Title, Text } = Typography;

export default function DashboardPage() {
  const { user } = useAuth();
  const navigate = useNavigate();

  const { data, isLoading } = useTodos({
    page: 1,
    pageSize: 10,
    sortBy: "createdAt",
    sortDirection: "desc",
  });

  return (
    <Space direction="vertical" size="large" style={{ width: "100%" }}>
      <div>
        <Title level={2}>Dashboard</Title>
        <Text type="secondary">
          Welcome back, {user?.name}. Here's your workspace.
        </Text>
      </div>

      <Row gutter={[16, 16]}>
        <Col xs={24} sm={12} lg={8}>
          <Card>
            <Statistic
              title="Total Todos"
              value={data?.totalRecords ?? 0}
              loading={isLoading}
              prefix={<UnorderedListOutlined />}
            />
          </Card>
        </Col>

        <Col xs={24} sm={12} lg={8}>
          <Card>
            <Statistic
              title="Workspace"
              value="Active"
              prefix={<CheckCircleOutlined />}
            />
          </Card>
        </Col>
      </Row>

      <Card title="Quick Actions">
        <Space wrap>
          <Button
            type="primary"
            icon={<UnorderedListOutlined />}
            onClick={() => navigate("/todos")}
          >
            View My Todos
          </Button>

          <Button
            icon={<PlusOutlined />}
            onClick={() =>
              navigate("/todos", { state: { openCreateModal: true } })
            }
          >
            Create a Todo
          </Button>
        </Space>
      </Card>
    </Space>
  );
}
