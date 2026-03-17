"use client";

import { useState, useEffect } from "react";
import { useSearchParams } from "next/navigation";
import styles from "../../admin/add-apis/add-apis.module.css";
import { apiService } from "@/app/services/api_service";
import toast from "react-hot-toast";
import { ApiDetails } from "@/app/interfaces/interface";
import VerifyUserWrapper from "@/app/components/VerifyUserWrapper";
import Spinner from "@/app/components/Spinner";

const syntaxHighlight = (json: any) => {
  if (!json) return "";
  let jsonStr = typeof json !== "string" ? JSON.stringify(json, null, 2) : json;
  jsonStr = jsonStr.replace(/&/g, "&amp;").replace(/</g, "&lt;").replace(/>/g, "&gt;");
  return jsonStr.replace(
    /("(\\u[a-zA-Z0-9]{4}|\\[^u]|[^\\"])*"(\s*:)?|\b(true|false|null)\b|-?\d+(?:\.\d*)?(?:[eE][+\-]?\d+)?)/g,
    (match) => {
      let color = "#b5cea8"; // number
      if (/^"/.test(match)) {
        if (/:$/.test(match)) {
          color = "#9cdcfe"; // key
        } else {
          color = "#ce9178"; // string
        }
      } else if (/true|false/.test(match)) {
        color = "#569cd6"; // boolean
      } else if (/null/.test(match)) {
        color = "#569cd6"; // null
      }
      return `<span style="color: ${color};">${match}</span>`;
    }
  );
};

export default function ViewApiDetailsPage() {
  const searchParams = useSearchParams();
  const apiId = Number(searchParams?.get('id'));

  // Placeholder for API details
  const [apiDetails, setApiDetails] = useState<ApiDetails | null>(null);
  const [inputValues, setInputValues] = useState<{ [key: string]: any }>({});
  const [apiKey, setApiKey] = useState("");
  const [isExecuting, setIsExecuting] = useState(false);
  const [executionResult, setExecutionResult] = useState<any>(null);

  useEffect(() => {
    if (!apiId) return;

    const fetchApiDetails = async () => {
      try {
        const data = await apiService.getApiWithParameters(apiId);
        setApiDetails(data);
      } catch (error) {
        console.error("Failed to load API details", error);
        toast.error("Failed to load API details");
      }
    };

    fetchApiDetails();
  }, [apiId]);

  // Handle input changes for child parameters under a specific root parameter
  const handleChildInputChange = (rootName: string, childName: string, value: any) => {
    setInputValues(prev => ({
      ...prev,
      [rootName]: {
        ...(prev[rootName] || {}),
        [childName]: value
      }
    }));
  };

  // Handle input changes for root parameters with no children
  const handleRootInputChange = (rootName: string, value: any) => {
    setInputValues(prev => ({
      ...prev,
      [rootName]: value
    }));
  };

  // Call API with user input
  const handleProceed = async (e: React.FormEvent) => {
    e.preventDefault();
    setIsExecuting(true);
    setExecutionResult(null);
    try {
      const payload = {
        apiId,
        apiKey,
        parameters: inputValues,
      };
      console.log(payload);
      const result = await apiService.callApi(payload);
      toast.success("API executed successfully!");
      console.log("API Result:", result);
      
      const responseData = result.data || result;
      // Depending on the exact structure, try to extract the inner result if present
      // e.g., if responseData has an "Account_Balance_Inquiry Res" key, etc.
      setExecutionResult(responseData);
    } catch (error: any) {
      toast.error(error?.response?.data?.message || "API call failed");
      console.error(error);
      setExecutionResult(error?.response?.data || { error: error.message });
    } finally {
      setIsExecuting(false);
    }
  };


  if (!apiDetails) {
    return (
      <div className={styles.container} style={{ textAlign: 'center', marginTop: '50px' }}>
        <p>Loading API details...</p>
      </div>
    );
  }

  return (
    <VerifyUserWrapper userrole="user"> 
    <div className={styles.container}>
      <div className={styles.header} style={{ display: 'flex', justifyContent: 'space-between', alignItems: 'center' }}>
        <h2 className={styles.title}>{apiDetails.title}</h2>
        <div style={{ display: 'flex', alignItems: 'center', gap: '1rem' }}>
          <label className={styles.label} htmlFor="apiKeyInput">API Key:</label>
          <input
            id="apiKeyInput"
            type="text"
            value={apiKey}
            onChange={e => setApiKey(e.target.value)}
            className={styles.input}
            placeholder="Enter API Key"
            style={{ minWidth: '200px' }}
          />
        </div>
      </div>
      <form onSubmit={handleProceed} className={styles.card}>
        {apiDetails.parameters.map((rootParam, rootIdx) => (
          <div key={rootIdx} style={{ marginBottom: '1rem', padding: '1rem', border: '1px solid #eaeaea', borderRadius: '8px', backgroundColor: '#fdfdfd' }}>
            <h3 style={{ marginBottom: '0.75rem', color: '#333', fontSize: '1.25rem' }}>{rootParam.name}</h3>
            
            {rootParam.childParameters.length === 0 ? (
              <div className={styles.formGroup}>
                <label className={styles.label} htmlFor={`input-${rootParam.name}`}>
                  {rootParam.name} {rootParam.isRequired && <span style={{color: 'red'}}>*</span>}
                </label>
                <input
                  id={`input-${rootParam.name}`}
                  type={rootParam.type === "int" ? "number" : rootParam.type === "boolean" ? "checkbox" : "text"}
                  value={rootParam.type === "boolean" ? undefined : (inputValues[rootParam.name] ?? "")}
                  checked={rootParam.type === "boolean" ? (inputValues[rootParam.name] ?? false) : undefined}
                  onChange={e =>
                    handleRootInputChange(
                      rootParam.name,
                      rootParam.type === "boolean" ? e.target.checked : e.target.value
                    )
                  }
                  className={styles.input}
                  required={rootParam.isRequired}
                />
              </div>
            ) : (
              <div style={{ display: 'flex', flexDirection: 'column', gap: '0.75rem' }}>
                {rootParam.childParameters.map((child, childIdx) => {
                  const val = inputValues[rootParam.name]?.[child.name] ?? (child.type === "boolean" ? false : "");
                  
                  return (
                    <div className={styles.formGroup} key={childIdx}>
                      <label className={styles.label} htmlFor={`input-${rootParam.name}-${child.name}`}>
                        {child.name} {child.isRequired && <span style={{color: 'red'}}>*</span>}
                      </label>
                      <input
                        id={`input-${rootParam.name}-${child.name}`}
                        type={child.type === "int" ? "number" : child.type === "boolean" ? "checkbox" : "text"}
                        value={child.type === "boolean" ? undefined : val}
                        checked={child.type === "boolean" ? val : undefined}
                        onChange={e =>
                          handleChildInputChange(
                            rootParam.name,
                            child.name,
                            child.type === "boolean" ? e.target.checked : e.target.value
                          )
                        }
                        className={styles.input}
                        required={child.isRequired}
                      />
                    </div>
                  );
                })}
              </div>
            )}
          </div>
        ))}
        <div className={styles.submitSection}>
          <button type="submit" className={`${styles.button} ${styles.primaryButton}`} disabled={isExecuting}>
            {isExecuting ? "Executing..." : "Proceed"}
          </button>
        </div>
      </form>

      {isExecuting ? (
        <div style={{ marginTop: '2rem', display: 'flex', justifyContent: 'center' }}>
          <Spinner />
        </div>
      ) : executionResult && (
        <div style={{ marginTop: '2rem', borderRadius: '8px', overflow: 'hidden', boxShadow: '0 4px 12px rgba(0,0,0,0.15)', border: '1px solid #333', backgroundColor: '#1e1e1e' }}>
          {/* Mac-like Window Header */}
          <div style={{ backgroundColor: '#2d2d2d', padding: '12px 16px', display: 'flex', alignItems: 'center', borderBottom: '1px solid #111' }}>
            <div style={{ display: 'flex', gap: '8px' }}>
              <div style={{ width: '12px', height: '12px', borderRadius: '50%', backgroundColor: '#ff5f56' }}></div>
              <div style={{ width: '12px', height: '12px', borderRadius: '50%', backgroundColor: '#ffbd2e' }}></div>
              <div style={{ width: '12px', height: '12px', borderRadius: '50%', backgroundColor: '#27c93f' }}></div>
            </div>
            <div style={{ flexGrow: 1, textAlign: 'center', color: '#999', fontSize: '0.85rem', fontWeight: 500, fontFamily: 'sans-serif' }}>
              Execution Result (JSON)
            </div>
            <div style={{ width: '44px' }}></div> {/* Spacer to keep title centered */}
          </div>
          {/* Body */}
          <div style={{ padding: '1.5rem', overflowX: 'auto', backgroundColor: '#1e1e1e' }}>
            <pre
              style={{
                margin: 0,
                whiteSpace: 'pre-wrap',
                wordWrap: 'break-word',
                fontSize: '0.9rem',
                fontFamily: 'Consolas, Monaco, "Courier New", monospace',
                lineHeight: '1.5',
                color: '#d4d4d4',
              }}
              dangerouslySetInnerHTML={{ __html: syntaxHighlight(executionResult) }}
            />
          </div>
        </div>
      )}
    </div>
    </VerifyUserWrapper>
  );
} 
