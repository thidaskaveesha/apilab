// This is a Server Component to satisfy static export requirements
import { Suspense } from "react";
import ClientViewApiPage from "./ClientPage";

export default function Page() {
  return (
    <Suspense fallback={<div>Loading...</div>}>
      <ClientViewApiPage />
    </Suspense>
  );
}