"use client";

import Link from "next/link";
import { usePathname } from "next/navigation";
import { useEffect, useRef, useState } from "react";
import styles from "./SideBar.module.css";

export default function SideBar() {
  const pathname = usePathname();
  const scrollRef = useRef<HTMLDivElement>(null);
  const [isClientAdmin, setIsClientAdmin] = useState(false);
  const [isMounted, setIsMounted] = useState(false);
 
    const handleLogout = () => {
        localStorage.clear();
        document.cookie = "auth_token=; path=/; max-age=0; SameSite=Strict";
        window.location.href = "/";
    };

  useEffect(() => {
    setIsMounted(true);
    // Check real role from login storage
    const role = localStorage.getItem("userRole");
    if (role && role.toLowerCase() === "admin") {
      setIsClientAdmin(true);
    }
  }, []);

  useEffect(() => {
    const handleWheel = (e: WheelEvent) => {
      if (window.innerWidth <= 768 && scrollRef.current) {
        if (e.deltaY !== 0) {
          e.preventDefault();
          scrollRef.current.scrollLeft += e.deltaY;
        }
      }
    };
    
    const el = scrollRef.current;
    if (el) {
      el.addEventListener("wheel", handleWheel, { passive: false });
    }
    return () => {
      if (el) {
        el.removeEventListener("wheel", handleWheel);
      }
    };
  }, []);

  // Use URL-based simulation for initial server render to prevent hydration mismatch,
  // but override with actual localStorage role once client mounts.
  const isAdmin = isMounted ? isClientAdmin : pathname.startsWith("/admin");

  const adminLinks = [
    { name: "Home", path: "/admin/home" },
    { name: "Add User", path: "/admin/add-user" },
    { name: "Manage Roles", path: "/admin/manage-roles" },
    { name: "View APIs", path: "/view-apis" },
    { name: "Manage APIs", path: "/admin/manage-apis" },
  ];

  const userLinks = [
    { name: "Home", path: "/home" },
    { name: "View APIs", path: "/view-apis" },
  ];

  const links = isAdmin ? adminLinks : userLinks;

  return (
    <div className={styles.sidebar}>
      <nav className={styles.nav}>
        <div className={styles.navTop} ref={scrollRef}>
          {links.map((link, index) => {
            const isActive = pathname === link.path;
            return (
              <Link
                key={index}
                href={link.path}
                className={`${styles.linkItem} ${isActive ? styles.active : ""}`}
              >
                {link.name}
              </Link>
            );
          })}
        </div>
        <div className={styles.navBottom}>
          <Link href="/" className={`${styles.linkItem} ${styles.logout}`} onClick={handleLogout}>
            Logout
          </Link>
        </div>
      </nav>
    </div>
  );
}