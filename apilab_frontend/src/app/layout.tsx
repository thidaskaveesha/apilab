import type { Metadata } from "next";
import { Google_Sans } from "next/font/google";
import { Toaster } from "react-hot-toast";
import "./globals.css";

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
    <html lang="en">
      <body className={`${googleSans.variable}`}>
        <Toaster position="top-right" />
        {children}
      </body>
    </html>
  );
}
