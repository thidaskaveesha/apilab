// This is a Server Component to satisfy static export requirements
import { Suspense } from "react";
import ClientEditApiPage from "./ClientPage";

export default function Page() {
  return (
    <Suspense fallback={<div>Loading...</div>}>
      <ClientEditApiPage />
    </Suspense>
  );
}