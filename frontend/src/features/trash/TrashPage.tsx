import { useState } from "react";
import {
  Alert,
  Button,
  Card,
  Empty,
  Input,
  message,
  Popconfirm,
  Space,
  Table,
  Tag,
  Typography,
} from "antd";
import {
  DeleteOutlined,
  UndoOutlined,
} from "@ant-design/icons";
import type { TableProps } from "antd";
import dayjs from "dayjs";

import type { Todo } from "../todos/types/todo.types";
import {
  usePermanentDeleteTodo,
  useRestoreTodo,
  useTrash,
} from "../todos/hooks/useTodos";

const { Title, Text } = Typography;

export default function TrashPage() {
  const [messageApi, contextHolder] = message.useMessage();

  const [page, setPage] = useState(1);
  const [pageSize, setPageSize] = useState(10);
  const [search, setSearch] = useState("");

  const queryParameters = {
    page,
    pageSize,
    search: search || undefined,
    sortBy: "updatedAt",
    sortDirection: "desc" as const,
  };

  const { data, isLoading, isError } = useTrash(queryParameters);

  const restoreMutation = useRestoreTodo();
  const permanentDeleteMutation = usePermanentDeleteTodo();
  const isMutating = restoreMutation.isPending || permanentDeleteMutation.isPending;

  const handleRestore = async (id: string) => {
    try {
      await restoreMutation.mutateAsync(id);
      messageApi.success("Todo restored successfully.");
    } catch (error) {
      messageApi.error(
        error instanceof Error ? error.message : "Unable to restore Todo."
      );
    }
  };

  const handlePermanentDelete = async (id: string) => {
    try {
      await permanentDeleteMutation.mutateAsync(id);
      messageApi.success("Todo permanently deleted.");
    } catch (error) {
      messageApi.error(
        error instanceof Error
          ? error.message
          : "Unable to permanently delete Todo."
      );
    }
  };

  const columns: TableProps<Todo>["columns"] = [
    {
      title: "Title",
      dataIndex: "title",
      key: "title",
      render: (title: string, record) => (
        <Space direction="vertical" size={0}>
          <Text strong>{title}</Text>
          {record.description && (
            <Text type="secondary" ellipsis>
              {record.description}
            </Text>
          )}
        </Space>
      ),
    },
    {
      title: "Priority",
      dataIndex: "priority",
      key: "priority",
      render: (priority: number) => {
        const config: Record<number, { label: string; color: string }> = {
          1: { label: "Low", color: "green" },
          2: { label: "Medium", color: "orange" },
          3: { label: "High", color: "red" },
        };

        const item = config[priority] ?? {
          label: "Unknown",
          color: "default",
        };

        return <Tag color={item.color}>{item.label}</Tag>;
      },
    },
    {
      title: "Deleted On",
      dataIndex: "deletedAt",
      key: "deletedAt",
      render: (date: string | null) =>
        date ? dayjs(date).format("DD MMM YYYY, hh:mm A") : "-",
    },
    {
      title: "Actions",
      key: "actions",
      width: 190,
      render: (_, record) => (
        <Space>
          <Button
            type="link"
            icon={<UndoOutlined />}
            loading={restoreMutation.isPending}
            onClick={() => handleRestore(record.id)}
            disabled={isMutating}
          >
            Restore
          </Button>

          <Popconfirm
            title="Permanently delete this Todo?"
            description="This action cannot be undone."
            okText="Delete permanently"
            okButtonProps={{ danger: true }}
            cancelText="Cancel"
            disabled={isMutating}
            onConfirm={() => handlePermanentDelete(record.id)}
          >
            <Button
              type="link"
              danger
              icon={<DeleteOutlined />}
              loading={permanentDeleteMutation.isPending}
              disabled={isMutating}
            >
              Delete
            </Button>
          </Popconfirm>
        </Space>
      ),
    },
  ];

  return (
    <>
      {contextHolder}

      <Space direction="vertical" size="large" style={{ width: "100%" }}>
        <div className="page-heading">
          <div>
            <Title level={3} style={{ margin: 0 }}>
              Trash
            </Title>
            <Text type="secondary">
              Restore deleted Todos or permanently remove them.
            </Text>
          </div>

          {/* <Button icon={<ReloadOutlined />} onClick={() => refetch()}>
            Refresh
          </Button> */}
        </div>

        <Alert
          type="warning"
          showIcon
          message="Permanently deleted Todos cannot be recovered."
        />

        <Card>
          <Space
            style={{
              width: "100%",
              justifyContent: "space-between",
              marginBottom: 16,
            }}
            wrap
          >
            <Input.Search
              placeholder="Search deleted Todos..."
              allowClear
              style={{ width: 280 }}
              onSearch={(value) => {
                setSearch(value);
                setPage(1);
              }}
            />

            <Text type="secondary">
              {data?.totalRecords ?? 0} deleted Todo(s)
            </Text>
          </Space>

          {isError ? (
            <Empty description="Unable to load Trash. Please try again." />
          ) : (
            <Table<Todo>
              rowKey="id"
              columns={columns}
              dataSource={data?.items ?? []}
              loading={isLoading}
              pagination={{
                current: page,
                pageSize,
                total: data?.totalRecords ?? 0,
                showSizeChanger: true,
                showTotal: (total) => `Total ${total} items`,
                onChange: (nextPage, nextPageSize) => {
                  setPage(nextPage);
                  setPageSize(nextPageSize);
                },
              }}
              scroll={{ x: 750 }}
            />
          )}
        </Card>
      </Space>
    </>
  );
}
