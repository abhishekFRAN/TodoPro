import { useState } from "react";
import { Alert, Button, Card, Form, Input, Typography } from "antd";
import { LockOutlined, MailOutlined, UserOutlined } from "@ant-design/icons";
import { Link, useNavigate } from "react-router-dom";

import { authService } from "../services/authService";
import { useAuth } from "../context/AuthContext";
import type { RegisterRequest } from "../types/auth.types";

const { Title, Text } = Typography;

export default function RegisterPage() {
  const [loading, setLoading] = useState(false);
  const [error, setError] = useState("");

  const { login } = useAuth();
  const navigate = useNavigate();

  const handleRegister = async (values: RegisterRequest) => {
    try {
      setLoading(true);
      setError("");

      const authData = await authService.register(values);

      login(authData);

      navigate("/dashboard", { replace: true });
    } catch (err) {
      setError(err instanceof Error ? err.message : "Unable to register.");
    } finally {
      setLoading(false);
    }
  };

  return (
    <div className="auth-page">
      <Card className="auth-card">
        <Title level={2}>Create your account</Title>
        <Text type="secondary">Start organizing your work with TodoPro.</Text>

        {error && (
          <Alert
            message={error}
            type="error"
            showIcon
            style={{ marginTop: 20 }}
          />
        )}

        <Form
          layout="vertical"
          onFinish={handleRegister}
          style={{ marginTop: 24 }}
          requiredMark={false}
        >
          <Form.Item
            label="Name"
            name="name"
            rules={[
              { required: true, message: "Name is required." },
              { min: 2, message: "Name must have at least 2 characters." },
              { max: 80, message: "Name cannot exceed 80 characters." },
            ]}
          >
            <Input
              prefix={<UserOutlined />}
              placeholder="Your name"
              size="large"
            />
          </Form.Item>

          <Form.Item
            label="Email"
            name="email"
            rules={[
              { required: true, message: "Email is required." },
              { type: "email", message: "Enter a valid email." },
            ]}
          >
            <Input
              prefix={<MailOutlined />}
              placeholder="Your email"
              size="large"
            />
          </Form.Item>

          <Form.Item
            label="Password"
            name="password"
            rules={[
              { required: true, message: "Password is required." },
              { min: 8, message: "Password must have at least 8 characters." },
            ]}
          >
            <Input.Password
              prefix={<LockOutlined />}
              placeholder="Create a password"
              size="large"
            />
          </Form.Item>

          <Button
            type="primary"
            htmlType="submit"
            block
            size="large"
            loading={loading}
          >
            Create account
          </Button>
        </Form>

        <Text>
          Already have an account? <Link to="/login">Login</Link>
        </Text>
      </Card>
    </div>
  );
}
