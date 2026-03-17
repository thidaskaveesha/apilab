"use client";

import { useEffect, useState, useRef } from "react";
import styles from "./viewapis.module.css";
import Fuse from "fuse.js";
import { apiService } from "@/app/services/api_service";
import { useRouter } from "next/navigation";
import { ApiModel } from "@/app/interfaces/interface";
import VerifyUserWrapper from "@/app/components/VerifyUserWrapper";

export default function ViewAPIsPage() {
  const [apis, setApis] = useState<ApiModel[]>([]);
  const [filteredApis, setFilteredApis] = useState<ApiModel[]>([]);
  const [search, setSearch] = useState("");
  const [isLoading, setIsLoading] = useState(true);
  const lastTrackedSearch = useRef("");
  const router = useRouter();

  useEffect(() => {
    loadApis();
  }, []);

    const fuse = new Fuse(apis, {
        keys: ["title"],
        threshold: 0.4, // lower = stricter, higher = fuzzier
    });

  const loadApis = async () => {
    try {
      setIsLoading(true);
      const data = await apiService.getApis();
      console.log("Loaded APIs:", data);
      setApis(data);
      setFilteredApis(data);
    } catch (err) {
      console.error("Error loading APIs", err);
    } finally {
      setIsLoading(false);
    }
  };

  const handleSearch = (e: React.ChangeEvent<HTMLInputElement>) => {
    const value = e.target.value;
    setSearch(value);

    if (!value) {
      setFilteredApis(apis);
      return;
    }

    const results = fuse.search(value);
    const filtered = results.map((result) => result.item);

    setFilteredApis(filtered);
  };

  const trackSearchCount = () => {
    const term = search.trim();
    if (term && term !== lastTrackedSearch.current) {
      const currentCount = parseInt(localStorage.getItem("searchCount") || "0", 10);
      localStorage.setItem("searchCount", (currentCount + 1).toString());
      lastTrackedSearch.current = term;
    }
  };

  const handleKeyDown = (e: React.KeyboardEvent<HTMLInputElement>) => {
    if (e.key === "Enter") {
      trackSearchCount();
    }
  };

  return (
    <VerifyUserWrapper userrole="user">
    <div className={styles.container}>
      <div className={styles.topBar}>
        <input
          type="text"
          placeholder="Search APIs..."
          value={search}
          onChange={handleSearch}
          onKeyDown={handleKeyDown}
          onBlur={trackSearchCount}
          className={styles.search}
        />
        
        {isLoading ? (
          <div className={styles.loaderContainer}>
            <div className={styles.spinner}></div>
            <p>Loading APIs...</p>
          </div>
        ) : (
          <div className={styles.buttonGroup}>
            {filteredApis.length > 0 ? (
              filteredApis.map((api) => (
                <button 
                  key={api.id} 
                  className={styles.apiButton}
                  onClick={() => router.push(`/view-apis/detail?id=${api.id}`)}
                >
                  {api.title}
                </button>
              ))
            ) : (
              <p className={styles.noResults}>No APIs found.</p>
            )}
          </div>
        )}
      </div>
    </div>
    </VerifyUserWrapper>
  );
}

