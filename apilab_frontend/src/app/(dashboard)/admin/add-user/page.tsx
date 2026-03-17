import VerifyUserWrapper from "@/app/components/VerifyUserWrapper";

export default function AddUserPage() {
  return (
    <VerifyUserWrapper userrole="admin"> 
    <div>
      <h1 style={{ fontSize: "1.75rem", marginBottom: "1rem", color: "#333", fontWeight: "600" }}>Add User</h1>
      <div style={{ padding: "2rem", backgroundColor: "#fff", borderRadius: "10px", border: "1px solid #eaeaea", color: "#666" }}>
        <p>This is a blank administrator page for adding new users.</p>
      </div>
    </div>
    </VerifyUserWrapper>
  );
}