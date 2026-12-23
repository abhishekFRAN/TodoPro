import { useState } from "react";
import {
  Table,
  Input,
  Select,
  Switch,
  Tag,
  Space,
  Typography,
  message,
  Popconfirm,
} from "antd";

import { useMutation, useQuery, useQueryClient } from "@tanstack/react-query";
import { useAuth } from "../../auth/context/AuthContext";
import { adminService } from "../services/adminServices";
import type { AdminUser } from "../types/admin.types";
import { SearchOutlined } from "@ant-design/icons";
import { useDebounce } from "../../../hooks/useDebounce";
export default function AdminUsersPage() {
  const { user: currentUser } = useAuth();
  const [search, setSearch] = useState("");
  const debouncedSearch = useDebounce(search, 400);

  const queryClient = useQueryClient();

  const [messageApi, contextHolder] = message.useMessage();

  const { data = [], isLoading } = useQuery({
    queryKey: ["admin", "users", debouncedSearch],
    queryFn: () => adminService.getUsers(debouncedSearch),
  });

  const roleMutation = useMutation({
    mutationFn: ({
      userId,
      role,
    }: {
      userId: string;
      role: "USER" | "ADMIN";
    }) => adminService.updateRole(userId, role),

    onSuccess: () => {
      messageApi.success("Role updated successfully.");

      queryClient.invalidateQueries({
        queryKey: ["admin"],
      });
    },

    onError: (error: Error) => {
      messageApi.error(error.message || "Unable to update role.");
    },
  });

  const statusMutation = useMutation({
    mutationFn: ({ userId, isActive }: { userId: string; isActive: boolean }) =>
      adminService.updateStatus(userId, isActive),

    onSuccess: () => {
      messageApi.success("Account status updated.");

      queryClient.invalidateQueries({
        queryKey: ["admin"],
      });
    },

    onError: (error: Error) => {
      messageApi.error(error.message || "Unable to update account status.");
    },
  });

  const columns = [
    {
      title: "Name",
      dataIndex: "name",
      key: "name",
    },
    {
      title: "Email",
      dataIndex: "email",
      key: "email",
    },
    {
      title: "Role",
      key: "role",
      render: (_: unknown, record: AdminUser) => (
        <Select
          value={record.role}
          disabled={record.userId === currentUser?.userId}
          style={{ width: 110 }}
          options={[
            { value: "USER", label: "USER" },
            { value: "ADMIN", label: "ADMIN" },
          ]}
          onChange={(role: "USER" | "ADMIN") => {
            roleMutation.mutate({
              userId: record.userId,
              role,
            });
          }}
        />
      ),
    },
    {
      title: "Status",
      key: "status",
      render: (_: unknown, record: AdminUser) => (
        <Tag color={record.isActive ? "success" : "error"}>
          {record.isActive ? "Active" : "Inactive"}
        </Tag>
      ),
    },
    {
      title: "Manage Account",
      key: "manage",
      render: (_: unknown, record: AdminUser) => (
        <Popconfirm
          title={
            record.isActive
              ? "Deactivate this account?"
              : "Activate this account?"
          }
          disabled={record.userId === currentUser?.userId}
          onConfirm={() =>
            statusMutation.mutate({
              userId: record.userId,
              isActive: !record.isActive,
            })
          }
        >
          <Switch
            checked={record.isActive}
            disabled={record.userId === currentUser?.userId}
            loading={statusMutation.isPending}
          />
        </Popconfirm>
      ),
    },
  ];

  return (
    <>
      {contextHolder}

      <Space direction="vertical" size="large" style={{ width: "100%" }}>
        <Typography.Title level={3}>User Management</Typography.Title>

        <Input
          placeholder="Search users by name or email"
          prefix={<SearchOutlined />}
          allowClear
          value={search}
          onChange={(e) => setSearch(e.target.value)}
          style={{ maxWidth: 400 }}
        />

        <Table<AdminUser>
          rowKey="userId"
          columns={columns}
          dataSource={data}
          loading={
            isLoading || roleMutation.isPending || statusMutation.isPending
          }
          pagination={{ pageSize: 10 }}
          scroll={{ x: 800 }}
        />
      </Space>
    </>
  );
}
