import { Card, Typography } from "antd";

const { Title, Text } = Typography;

export default function TrashPage() {
  return (
    <Card>
      <Title level={2}>Trash</Title>
      <Text type="secondary">
        Deleted Todos will appear here. Trash management is our next UI feature.
      </Text>
    </Card>
  );
}
