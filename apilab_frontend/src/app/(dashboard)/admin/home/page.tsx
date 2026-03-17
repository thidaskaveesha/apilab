"use client";

import { useEffect, useState } from "react";
import Link from "next/link";
import styles from "../admin-home.module.css";
import { apiService } from "@/app/services/api_service";
import { ApiModel } from "@/app/interfaces/interface";
import VerifyUserWrapper from "@/app/components/VerifyUserWrapper";

export default function AdminDashboardPage() {
    const [apiCount, setApiCount] = useState<number>(0);
    const [isLoading, setIsLoading] = useState(true);

    useEffect(() => {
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
        <VerifyUserWrapper userrole="admin"> 
        <div className={styles.dashboardContainer}>
            <h1 className={styles.welcomeHeading}>Admin Dashboard</h1>
            <p className={styles.subHeading}>Manage the API Lab, endpoints, and system resources.</p>

            <div className={styles.statsGrid}>
                <div className={styles.statCard}>
                    <div className={styles.statValue}>
                        {isLoading ? "-" : apiCount}
                    </div>
                    <div className={styles.statLabel}>Total APIs Managed</div>
                </div>
                <div className={styles.statCard}>
                    <div className={styles.statValue}>Active</div>
                    <div className={styles.statLabel}>System Status</div>
                </div>
            </div>

            <div className={styles.actionsGrid}>
                <div className={styles.actionSection}>
                    <h3>Add New API</h3>
                    <p>
                        Design and deploy a new API endpoint along with detailed parameter specifications
                        and payload requirements.
                    </p>
                    <Link href="/admin/add-apis" className={styles.primaryButton}>
                        + Create API
                    </Link>
                </div>

                <div className={styles.actionSection}>
                    <h3>Manage Existing APIs</h3>
                    <p>
                        Review, modify, or deprecate currently active API resources. Ensure parameter 
                        structures are up to date.
                    </p>
                    <Link href="/admin/manage-apis" className={styles.secondaryButton}>
                        Manage APIs
                    </Link>
                </div>
            </div>
        </div>
        </VerifyUserWrapper>
    );
}
