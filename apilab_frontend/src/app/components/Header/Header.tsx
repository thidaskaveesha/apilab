"use client";
import Image from "next/image";
import { useRouter } from "next/navigation";
import { useEffect, useState } from "react";
import styles from "./Header.module.css";

export default function Header() {
  const router = useRouter();
  const [username, setUsername] = useState<string | null>(null);

  useEffect(() => {
    setUsername(localStorage.getItem('username'));
  }, []);

  const handleLogout = () => {
    document.cookie = "auth_token=; path=/; max-age=0; SameSite=Strict";
    localStorage.clear();
    router.push("/");
  };
  return (
    <header className={styles.header}>
      <div className={styles.logoContainer}>
        {/* Assumes you have a logo.png in public folder, mapping it here. Adjust width and height to your logo. */}
        <Image src="/logo.png" alt="Seylan Logo" width={60} height={20} className={styles.logo} unoptimized/>
        <span className={styles.brandName}><span className={styles.colorOcean}>API</span><span className={styles.colorBlue}>:Lab</span></span>
      </div>
      <div className={styles.userContainer}>
        <div className={styles.userAvatar}>
          <Image src="/userlogo.png" alt="User Profile" width={60} height={20} className={styles.userImage} unoptimized />
        </div>
        <span className={styles.userName}>{username || 'User'}</span>
      </div>
    </header>
  );
}