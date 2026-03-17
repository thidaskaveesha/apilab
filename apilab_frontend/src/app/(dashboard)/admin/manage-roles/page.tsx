import VerifyUserWrapper from "@/app/components/VerifyUserWrapper";

export default function ManageRolesPage() {
  return (
    <VerifyUserWrapper userrole="admin"> 
    <div>
      <h1 style={{ fontSize: "1.75rem", marginBottom: "1rem", color: "#333", fontWeight: "600" }}>Manage User Roles</h1>
      <div style={{ padding: "2rem", backgroundColor: "#fff", borderRadius: "10px", border: "1px solid #eaeaea", color: "#666" }}>
        <p>This is a blank administrator page for managing user roles.</p>
      </div>
    </div>
    </VerifyUserWrapper> 
  );
} 