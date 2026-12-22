import { useQuery } from "@tanstack/react-query";
import { Card, Col, Row, Statistic, Spin, Alert } from "antd";
import { adminService } from "../services/adminServices";

export default function AdminDashboardPage() {
  const { data, isLoading, isError } = useQuery({
    queryKey: ["admin", "dashboard"],
    queryFn: adminService.getDashboard,
  });

  if (isLoading) return <Spin size="large" />;

  if (isError || !data) {
    return <Alert type="error" message="Unable to load admin dashboard." />;
  }

  return (
    <>
      <h2>Admin Dashboard</h2>

      <Row gutter={[16, 16]}>
        <Col xs={24} sm={12} lg={6}>
          <Card>
            <Statistic title="Total Users" value={data.totalUsers} />
          </Card>
        </Col>

        <Col xs={24} sm={12} lg={6}>
          <Card>
            <Statistic title="Active Users" value={data.activeUsers} />
          </Card>
        </Col>

        <Col xs={24} sm={12} lg={6}>
          <Card>
            <Statistic title="Inactive Users" value={data.inactiveUsers} />
          </Card>
        </Col>

        <Col xs={24} sm={12} lg={6}>
          <Card>
            <Statistic title="Total Todos" value={data.totalTodos} />
          </Card>
        </Col>
      </Row>
    </>
  );
}
