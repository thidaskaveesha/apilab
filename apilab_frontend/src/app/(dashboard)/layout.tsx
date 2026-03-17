import type { Metadata } from "next";
import { Google_Sans } from "next/font/google";
import SideBar from "../components/sidebar/SideBar";
import Header from "../components/Header/Header";
import styles from "./dashboard.module.css"

const googleSans = Google_Sans({
  variable: "--font-google-sans",
  subsets: ["latin"],
});       

export const metadata: Metadata = {
  title: "API Lab",
  description: "A platform for testing and exploring Seylan APIs.",
};

export default function RootLayout({
  children,
}: Readonly<{
  children: React.ReactNode;
}>) {
  return (
    <>
      <div className={`${googleSans.variable} ${styles.layoutWrapper}`}>
          <div className={styles.headerWrapper}>
            <Header/> 
          </div>
          <div className={styles.contentContainer}>
              <div className={styles.sidebarDock}>
                <SideBar/> 
              </div>
              <main className={styles.mainContent}>
                {children}
              </main>
          </div>
      </div>
    </>
  );
}
