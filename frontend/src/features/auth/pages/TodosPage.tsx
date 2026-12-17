import { Card, Typography } from "antd";

const { Title, Text } = Typography;

export default function TodosPage() {
  return (
    <div style={{ padding: 32 }}>
      <Card>
        <Title level={2}>My Todos</Title>
        <Text type="secondary">
          Todo management UI will be implemented next.
        </Text>
      </Card>
    </div>
  );
}
