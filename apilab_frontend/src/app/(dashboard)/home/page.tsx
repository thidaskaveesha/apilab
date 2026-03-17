"use client";

import { useEffect, useState } from "react";
import Link from "next/link";
import styles from "./home.module.css";
import { apiService } from "@/app/services/api_service";
import { ApiModel } from "@/app/interfaces/interface";
import VerifyUserWrapper from "@/app/components/VerifyUserWrapper";

export default function UserHome() {
    const [apiCount, setApiCount] = useState<number>(0);
    const [searchCount, setSearchCount] = useState<number>(0);
    const [isLoading, setIsLoading] = useState(true);
    const [username, setUsername] = useState<string>("User");

    useEffect(() => {
        // Load search count from local storage
        const storedSearchCount = parseInt(localStorage.getItem("searchCount") || "0", 10);
        const username = localStorage.getItem("username") || "User";
        setUsername(username);
        setSearchCount(storedSearchCount);

        async function fetchStats() {
            try {
                const apis: ApiModel[] = await apiService.getApis();
                setApiCount(apis.length);
            } catch (error) {
                console.error("Failed to fetch APIs for stats", error);
            } finally {
                setIsLoading(false);
            }
        }
        fetchStats();
    }, []);

    return (
        <VerifyUserWrapper userrole="user"> 
        <div className={styles.dashboardContainer}>
            <h1 className={styles.welcomeHeading}>Welcome, {username}!</h1>
            <p className={styles.subHeading}>Here is what's happening in your API Lab workspace.</p>

            <div className={styles.statsGrid}>
                <div className={styles.statCard}>
                    <div className={styles.statValue}>
                        {isLoading ? "-" : apiCount}
                    </div>
                    <div className={styles.statLabel}>Available APIs</div>
                </div>
                <div className={styles.statCard}>
                    <div className={styles.statValue}>{searchCount}</div>
                    <div className={styles.statLabel}>Total Searches</div>
                </div>
            </div>

            <div className={styles.actionSection}>
                <h3>Explore the API Directory</h3>
                <p>
                    Browse through our comprehensive directory of APIs. Search, view parameters, and understand 
                    endpoints designed to enhance your integrations quickly and seamlessly.
                </p>
                <Link href="/view-apis" className={styles.primaryButton}>
                    View APIs
                </Link>
            </div>
        </div>
        </VerifyUserWrapper >
    );
}
