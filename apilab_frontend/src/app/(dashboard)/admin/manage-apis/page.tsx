"use client";

import { useEffect, useState } from "react";
import Link from "next/link";
import styles from "./manage-apis.module.css";
import { apiService } from "@/app/services/api_service";
import toast from "react-hot-toast";
import { ApiModel } from "@/app/interfaces/interface";
import VerifyUserWrapper from "@/app/components/VerifyUserWrapper";
 

export default function ManageAPIsPage() {
  const [apis, setApis] = useState<ApiModel[]>([]);
  const [isLoading, setIsLoading] = useState(true);

  useEffect(() => {
    fetchApis();
  }, []);

  const fetchApis = async () => {
    try {
      setIsLoading(true);
      const data = await apiService.getApis();
      setApis(data);
    } catch (error) {
      toast.error("Failed to fetch APIs");
      console.error(error);
    } finally {
      setIsLoading(false);
    }
  };

  const handleDelete = async (id: number, title: string) => {
    if (!window.confirm(`Are you sure you want to delete the API "${title}"?`)) {
      return;
    }

    try {
      await apiService.deleteApi(id);
      toast.success("API deleted successfully");
      fetchApis(); // Refresh list
    } catch (error) {
      toast.error("Failed to delete API");
      console.error(error);
    }
  };

  return (
    <VerifyUserWrapper userrole="admin">
    <div className={styles.container}>
      <div className={styles.title}>
        Manage APIs
        <Link href="/admin/add-apis" className={styles.addButton}>
          + Add New API
        </Link>
      </div>

      <div className={styles.tableContainer}>
        {isLoading ? (
          <div className={styles.loaderContainer}>
            <div className={styles.spinner}></div>
            <p>Loading APIs...</p>
          </div>
        ) : (
          <table className={styles.table}>
            <thead>
              <tr>
                <th className={styles.th}>Title</th>
                <th className={styles.th}>Method</th>
                <th className={styles.th}>Resource</th>
                <th className={styles.th}>Actions</th>
              </tr>
            </thead>
            <tbody>
              {apis.map((api) => (
                <tr key={api.id} className={styles.tr}>
                  <td className={styles.td}>{api.title}</td>
                  <td className={styles.td}>
                    <span
                      className={`${styles.methodBadge} ${
                        styles[api.method.toUpperCase()] || styles.GET
                      }`}
                    >
                      {api.method.toUpperCase()}
                    </span>
                  </td>
                  <td className={styles.td}>{api.resource}</td>
                  <td className={styles.td}>
                    <div className={styles.actionGroup}>
                      <Link 
                        href={`/admin/edit-api?id=${api.id}`} 
                        className={styles.editBtn}
                      >
                        Edit
                      </Link>
                      <button 
                        onClick={() => handleDelete(api.id, api.title)}
                        className={styles.deleteBtn}
                      >
                        Delete
                      </button>
                    </div>
                  </td>
                </tr>
              ))}
              {apis.length === 0 && (
                <tr>
                  <td colSpan={4} className={styles.td} style={{ textAlign: "center" }}>
                    No APIs found.
                  </td>
                </tr>
              )}
            </tbody>
          </table>
        )}
      </div>
    </div>
    </VerifyUserWrapper>
  );
}