import axios, { AxiosError, type InternalAxiosRequestConfig } from "axios";

const baseURL = import.meta.env.VITE_API_BASE_URL;

const axiosInstance = axios.create({
  baseURL,
  withCredentials: true,
  headers: {
    "Content-Type": "application/json",
  },
});

const rawAxios = axios.create({
  baseURL,
  withCredentials: true,
});

let csrfToken: string | null = null;

let refreshPromise: Promise<void> | null = null;

let csrfPromise: Promise<string> | null = null;

async function getCsrfToken(): Promise<string> {
  if (csrfToken) return csrfToken;

  if (!csrfPromise) {
    csrfPromise = rawAxios
      .get("/auth/csrf")
      .then((response) => {
        csrfToken = response.data.csrfToken as string;
        return csrfToken;
      })
      .finally(() => {
        csrfPromise = null;
      });
  }

  return csrfPromise;
}

function isUnsafeMethod(method?: string) {
  return !["get", "head", "options"].includes((method ?? "get").toLowerCase());
}

axiosInstance.interceptors.request.use(async (config) => {
  if (isUnsafeMethod(config.method)) {
    const token = await getCsrfToken();

    config.headers.set("X-CSRF-TOKEN", token);
  }

  return config;
});

axiosInstance.interceptors.response.use(
  (response) => {
    const url = response.config.url ?? "";
    if (
      url.includes("/auth/login") ||
      url.includes("/auth/register") ||
      url.includes("/auth/logout")
    ) {
      csrfToken = null;
    }
    return response;
  },
  async (error: AxiosError) => {
    const originalRequest = error.config as
      | (InternalAxiosRequestConfig & { _retry?: boolean })
      | undefined;

    if (
      error.response?.status !== 401 ||
      !originalRequest ||
      originalRequest._retry ||
      originalRequest.url?.includes("/auth/login") ||
      originalRequest.url?.includes("/auth/register") ||
      originalRequest.url?.includes("/auth/refresh") ||
      originalRequest.url?.includes("/auth/logout")
    ) {
      return Promise.reject(error);
    }

    originalRequest._retry = true;

    try {
      if (!refreshPromise) {
        refreshPromise = (async () => {
          const token = await getCsrfToken();

          await rawAxios.post(
            "/auth/refresh",
            {},
            {
              headers: {
                "X-CSRF-TOKEN": token,
              },
            }
          );
          csrfToken = null;
        })().finally(() => {
          refreshPromise = null;
        });
      }

      await refreshPromise;

      return axiosInstance(originalRequest);
    } catch (refreshError) {
      window.dispatchEvent(new Event("todopro:session-expired"));

      return Promise.reject(refreshError);
    }
  }
);

export default axiosInstance;
