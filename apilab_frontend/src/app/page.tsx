"use client";
import { useState } from "react";
import styles from "./page.module.css";
import { useRouter } from "next/navigation";
import toast from "react-hot-toast";
import { loginService } from "./services/login_service";

export default function Home() {
  const [username, setUsername] = useState("");
  const [password, setPassword] = useState("");
  const [isLoading, setIsLoading] = useState(false);

  const router = useRouter();

  const handleLogin = async () => {
    if (!username || !password) {
      toast.error("Please enter username and password");
      return;
    }

    setIsLoading(true);

    try {
      const data = await loginService.login(username, password);

      if (data.status) {
        if (data.userData) {
          if (!data.userData.isActive) {
            toast.error("user is disabled");
            setIsLoading(false);
            return;
          }

          if (data.token) {
            document.cookie = `auth_token=${data.token}; path=/; max-age=86400; SameSite=Strict`;
            toast.success("Login successful");
            localStorage.setItem("userRole", data.userData.userRole);
            localStorage.setItem("username", data.userData.username);
            
            if (data.userData.userRole === "admin" || data.userData.userRole === "Admin") {
              router.push("/admin/home");
            } else {
              router.push("/home");
            }
          } else {
            toast.error("Token missing in response");
          }
        }
      } else {
        toast.error(data.message || "Invalid credentials");
      }
    } catch (error: any) {
      toast.error(error.response?.data?.message || "Server connection failed");
      console.error(error);
    } finally {
      setIsLoading(false);
    }
  };

  return (
    <div className={styles.container}>
      <div className={styles.card}>
        <h2 className={styles.FormHeader}>API : LAB</h2>
        <div className={styles.inputField}>
          <label htmlFor="username">Username</label>
          <input type="text" id="username" placeholder="Enter your username" value={username}
            onChange={(e) => setUsername(e.target.value)} />
        </div>
        <div className={styles.inputField}>
          <label htmlFor="password">Password</label>
          <input type="password" id="password" placeholder="Enter your password" value={password}
            onKeyDown={(e) => e.key === 'Enter' && handleLogin()}
            onChange={(e) => setPassword(e.target.value)} />
        </div>
        <button className={styles.loginButton} onClick={handleLogin} disabled={isLoading}>
          {isLoading ? "Logging in..." : "Login"}
        </button>
        <span className={styles.credit}>Developed by IT-SE Team @ Seylan Bank PLC | 2026</span>
      </div>
    </div>
  );
}