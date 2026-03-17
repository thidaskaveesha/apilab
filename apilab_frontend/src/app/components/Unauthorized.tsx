import React from "react";
import styles from "./Unauthorized.module.css";

export default function Unauthorized() {
  return (
    <div className={styles.unauthContainer}>
      <div className={styles.card}>
        <h2 className={styles.title}>Unauthorized</h2>
        <p className={styles.message}>User verification failed. Invalid token or username.</p>
      </div>
    </div>
  );
}
