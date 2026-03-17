import axios from "axios";

// Create an Axios instance with base configuration
const axiosClient = axios.create({
  baseURL: process.env.NEXT_PUBLIC_API_URL || "http://localhost:5298/api",
  headers: {
    "Content-Type": "application/json",
  },
});

// Request interceptor to attach JWT token
axiosClient.interceptors.request.use(
  (config) => {
    let token = null;

    // Check if we are in the browser
    if (typeof document !== "undefined") {
      const tokenRow = document.cookie
        .split("; ")
        .find((row) => row.startsWith("auth_token="));

      if (tokenRow) {
        token = tokenRow.split("=")[1];
      }
    }

    if (token) {
      config.headers.Authorization = `Bearer ${token}`;
    }

    return config;
  },
  (error) => {
    return Promise.reject(error);
  }
);

export default axiosClient;
