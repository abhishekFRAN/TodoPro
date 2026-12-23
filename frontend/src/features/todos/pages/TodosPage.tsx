import { useEffect, useState } from "react";
import { useLocation, useNavigate } from "react-router-dom";
import {
  Alert,
  Button,
  Card,
  DatePicker,
  Form,
  Input,
  Modal,
  Popconfirm,
  Select,
  Space,
  Table,
  Tag,
  Typography,
  message,
} from "antd";

import type { TableProps } from "antd";
import {
  PlusOutlined,
  SearchOutlined,
  EditOutlined,
  DeleteOutlined,
} from "@ant-design/icons";

import dayjs, { type Dayjs } from "dayjs";

import {
  TodoPriority,
  TodoStatus,
  type Todo,
  type CreateTodoRequest,
  type UpdateTodoRequest,
  type TodoQueryParameters,
} from "../types/todo.types";

import {
  useTodos,
  useCreateTodo,
  useUpdateTodo,
  useDeleteTodo,
} from "../hooks/useTodos";
import { useDebounce } from "../../../hooks/useDebounce";

const { Title, Text } = Typography;
const { TextArea } = Input;

interface TodoFormValues {
  title: string;
  description?: string;
  priority: TodoPriority;
  status?: TodoStatus;
  dueDate?: Dayjs | null;
}

const statusLabels: Record<TodoStatus, string> = {
  [TodoStatus.Pending]: "Pending",
  [TodoStatus.InProgress]: "In Progress",
  [TodoStatus.Completed]: "Completed",
};

const priorityLabels: Record<TodoPriority, string> = {
  [TodoPriority.Low]: "Low",
  [TodoPriority.Medium]: "Medium",
  [TodoPriority.High]: "High",
};

export default function TodosPage() {
  const [form] = Form.useForm<TodoFormValues>();

  const [page, setPage] = useState(1);
  const [pageSize, setPageSize] = useState(10);
  const [searchInput, setSearchInput] = useState("");
  const debouncedSearch = useDebounce(searchInput, 400);
  const [status, setStatus] = useState<TodoStatus | undefined>();
  const [priority, setPriority] = useState<TodoPriority | undefined>();

  const [sortBy, setSortBy] = useState("createdAt");
  const [sortDirection, setSortDirection] = useState<"asc" | "desc">("desc");

  const [modalOpen, setModalOpen] = useState(false);
  const [editingTodo, setEditingTodo] = useState<Todo | null>(null);

  useEffect(() => {
    setPage(1);
  }, [debouncedSearch]);

  const location = useLocation();
  const navigate = useNavigate();

  const [messageApi, contextHolder] = message.useMessage();

  const parameters: TodoQueryParameters = {
    page,
    pageSize,
    search: debouncedSearch.trim() || undefined,
    status,
    priority,
    sortBy,
    sortDirection,
  };

  const todosQuery = useTodos(parameters);
  const createMutation = useCreateTodo();
  const updateMutation = useUpdateTodo();
  const deleteMutation = useDeleteTodo();
  const isSaving = createMutation.isPending || updateMutation.isPending;

  const openCreateModal = () => {
    setEditingTodo(null);

    form.resetFields();

    form.setFieldsValue({
      priority: TodoPriority.Medium,
      status: TodoStatus.Pending,
    });

    setModalOpen(true);
  };

  useEffect(() => {
    const state = location.state as { openCreateModal?: boolean } | null;

    if (state?.openCreateModal) {
      openCreateModal();
      navigate(location.pathname, { replace: true, state: null });
    }
  }, [location.pathname, location.state, navigate]);

  const openEditModal = (todo: Todo) => {
    setEditingTodo(todo);

    form.setFieldsValue({
      title: todo.title,
      description: todo.description ?? "",
      priority: todo.priority,
      status: todo.status,
      dueDate: todo.dueDate ? dayjs(todo.dueDate) : null,
    });

    setModalOpen(true);
  };

  const handleSave = async () => {
    try {
      const values = await form.validateFields();

      const dueDate = values.dueDate ? values.dueDate.toISOString() : null;

      if (editingTodo) {
        const request: UpdateTodoRequest = {
          title: values.title.trim(),
          description: values.description?.trim() || "",
          priority: values.priority,
          status: values.status ?? TodoStatus.Pending,
          dueDate,
        };

        await updateMutation.mutateAsync({
          id: editingTodo.id,
          request,
        });

        messageApi.success("Todo updated successfully.");
      } else {
        const request: CreateTodoRequest = {
          title: values.title.trim(),
          description: values.description?.trim() || "",
          priority: values.priority,
          dueDate,
        };

        await createMutation.mutateAsync(request);

        messageApi.success("Todo created successfully.");
      }

      setModalOpen(false);
      form.resetFields();
    } catch (error) {
      if (error instanceof Error) {
        messageApi.error(error.message);
      }
    }
  };

  const handleDelete = async (id: string) => {
    try {
      await deleteMutation.mutateAsync(id);
      messageApi.success("Todo moved to Trash.");
    } catch (error) {
      messageApi.error(
        error instanceof Error ? error.message : "Delete failed."
      );
    }
  };

  const handleTableChange: TableProps<Todo>["onChange"] = (
    pagination,
    _filters,
    sorter
  ) => {
    if (pagination.current) {
      setPage(pagination.current);
    }

    if (pagination.pageSize) {
      setPageSize(pagination.pageSize);
    }

    const activeSorter = Array.isArray(sorter) ? sorter[0] : sorter;

    if (activeSorter?.field) {
      setSortBy(String(activeSorter.field));
      setSortDirection(activeSorter.order === "ascend" ? "asc" : "desc");
    }
  };

  const getDisabledTime = (selectedDate: Dayjs | null) => {
    const now = dayjs();

    if (!selectedDate || !selectedDate.isSame(now, "day")) {
      return {};
    }
    const currentHour = now.hour();
    const currentMinute = now.minute();

    return {
      disabledHours: () =>
        Array.from({ length: currentHour }, (_, hour) => hour),
      disabledMinutes: (selectedHour: number) =>
        selectedHour === currentHour ? Array.from({ length: currentMinute }, (_, minute) => minute) : [],
    };
  };

  const columns: TableProps<Todo>["columns"] = [
    {
      title: "Title",
      dataIndex: "title",
      key: "title",
      sorter: true,
      render: (title: string, todo: Todo) => (
        <Space direction="vertical" size={0}>
          <Text strong>{title}</Text>
          <Text type="secondary" style={{ fontSize: 12 }}>
            {todo.description || "No description"}
          </Text>
        </Space>
      ),
    },
    {
      title: "Status",
      dataIndex: "status",
      key: "status",
      render: (value: TodoStatus) => {
        const color =
          value === TodoStatus.Completed
            ? "success"
            : value === TodoStatus.InProgress
              ? "processing"
              : "default";

        return <Tag color={color}>{statusLabels[value]}</Tag>;
      },
    },
    {
      title: "Priority",
      dataIndex: "priority",
      key: "priority",
      render: (value: TodoPriority) => {
        const color =
          value === TodoPriority.High
            ? "red"
            : value === TodoPriority.Medium
              ? "orange"
              : "blue";

        return <Tag color={color}>{priorityLabels[value]}</Tag>;
      },
    },
    {
      title: "Due Date",
      dataIndex: "dueDate",
      key: "dueDate",
      sorter: true,
      render: (value: string | null) =>
        value ? dayjs(value).format("DD MMM YYYY") : "-",
    },
    {
      title: "Created",
      dataIndex: "createdAt",
      key: "createdAt",
      sorter: true,
      render: (value: string) => dayjs(value).format("DD MMM YYYY"),
    },
    {
      title: "Actions",
      key: "actions",
      render: (_, todo) => (
        <Space>
          <Button
            type="text"
            icon={<EditOutlined />}
            onClick={() => openEditModal(todo)}
            disabled={deleteMutation.isPending}
          />

          <Popconfirm
            title="Move this Todo to Trash?"
            description="You can restore it later."
            okText="Move to Trash"
            cancelText="Cancel"
            disabled={deleteMutation.isPending}
            onConfirm={() => handleDelete(todo.id)}
          >
            <Button danger type="text" icon={<DeleteOutlined />} disabled={deleteMutation.isPending} />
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
            <Title level={2} style={{ margin: 0 }}>
              My Todos
            </Title>
            <Text type="secondary">Manage your tasks and stay productive.</Text>
          </div>

          <Button
            type="primary"
            icon={<PlusOutlined />}
            onClick={openCreateModal}
          >
            Create Todo
          </Button>
        </div>

        <Card>
          <Space wrap style={{ marginBottom: 20 }}>
            <Input
              placeholder="Search Todos..."
              prefix={<SearchOutlined />}
              value={searchInput}
              allowClear
              style={{ width: 240 }}
              onChange={(event) => setSearchInput(event.target.value)}

            />

            <Select
              placeholder="Filter status"
              allowClear
              style={{ width: 150 }}
              value={status}
              options={Object.entries(statusLabels).map(([value, label]) => ({
                value: Number(value),
                label,
              }))}
              onChange={(value) => {
                setPage(1);
                setStatus(value);
              }}
            />

            <Select
              placeholder="Filter priority"
              allowClear
              style={{ width: 150 }}
              value={priority}
              options={Object.entries(priorityLabels).map(([value, label]) => ({
                value: Number(value),
                label,
              }))}
              onChange={(value) => {
                setPage(1);
                setPriority(value);
              }}
            />

            <Button
              onClick={() => {
                setSearchInput("");
                setStatus(undefined);
                setPriority(undefined);
                setPage(1);
              }}
            >
              Clear filters
            </Button>
          </Space>

          {todosQuery.isError && (
            <Alert
              type="error"
              showIcon
              message="Unable to load Todos"
              description={
                todosQuery.error instanceof Error
                  ? todosQuery.error.message
                  : "Please try again."
              }
              style={{ marginBottom: 16 }}
            />
          )}

          <Table<Todo>
            rowKey="id"
            columns={columns}
            dataSource={todosQuery.data?.items ?? []}
            loading={todosQuery.isLoading}
            onChange={handleTableChange}
            pagination={{
              current: page,
              pageSize,
              total: todosQuery.data?.totalRecords ?? 0,
              showSizeChanger: true,
              pageSizeOptions: [5, 10, 20, 50],
              showTotal: (total) => `Total ${total} Todos`,
            }}
            scroll={{ x: 850 }}
          />
        </Card>
      </Space>

      <Modal
        title={editingTodo ? "Edit Todo" : "Create Todo"}
        open={modalOpen}
        onCancel={() => !isSaving && setModalOpen(false)}
        onOk={handleSave}
        confirmLoading={isSaving}
        cancelButtonProps={{ disabled: isSaving }}
        closable={!isSaving}
        maskClosable={!isSaving}
        okText={editingTodo ? "Save Changes" : "Create"}
        destroyOnHidden
      >
        <Form form={form} layout="vertical" >
          <Form.Item
            label="Title"
            name="title"
            rules={[
              {
                required: true,
                whitespace: true,
                message: "Title is required.",
              },
              { max: 120, message: "Maximum 120 characters." },
            ]}
          >
            <Input placeholder="What needs to be done?" />
          </Form.Item>

          <Form.Item
            label="Description"
            name="description"
            rules={[{ max: 1000, message: "Maximum 1000 characters." }]}
          >
            <TextArea rows={3} placeholder="Add more details..." />
          </Form.Item>

          <Form.Item
            label="Priority"
            name="priority"
            rules={[{ required: true }]}
          >
            <Select
              options={[
                { value: TodoPriority.Low, label: "Low" },
                { value: TodoPriority.Medium, label: "Medium" },
                { value: TodoPriority.High, label: "High" },
              ]}
            />
          </Form.Item>

          {editingTodo && (
            <Form.Item
              label="Status"
              name="status"
              rules={[{ required: true }]}
            >
              <Select
                options={[
                  { value: TodoStatus.Pending, label: "Pending" },
                  { value: TodoStatus.InProgress, label: "In Progress" },
                  { value: TodoStatus.Completed, label: "Completed" },
                ]}
              />
            </Form.Item>
          )}

          <Form.Item label="Due Date" name="dueDate">
            <DatePicker
              style={{ width: "100%" }}
              showTime
              format="DD MMM YYYY HH:mm"
              disabledDate={(current) =>
                Boolean(current.isBefore(dayjs().startOf("day")))
              }
              disabledTime={getDisabledTime}
            />
          </Form.Item>
        </Form>
      </Modal>
    </>
  );
}
