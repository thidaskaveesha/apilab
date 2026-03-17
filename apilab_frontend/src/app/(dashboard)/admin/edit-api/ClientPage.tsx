"use client";

import { useState, useEffect } from "react";
import { apiService } from "@/app/services/api_service";
import toast from "react-hot-toast";
import { useRouter, useSearchParams } from "next/navigation";
import styles from "../add-apis/add-apis.module.css";
import { ApiFormData, Parameter, ChildParameter } from "@/app/interfaces/interface";
import VerifyUserWrapper from "@/app/components/VerifyUserWrapper";

export default function EditAPIsPage() {
  const router = useRouter();
  const searchParams = useSearchParams();
  const apiId = Number(searchParams?.get('id'));
  
  const [isSubmitting, setIsSubmitting] = useState(false);
  const [isLoading, setIsLoading] = useState(true);

  // Form State
  const [formData, setFormData] = useState<ApiFormData>({
    title: "",
    resource: "",
    method: "GET",
    apiKey: "",
    parameters: [],
  });

  useEffect(() => {
    if (apiId) {
      loadApiData();
    }
  }, [apiId]);

  const loadApiData = async () => {
    try {
      setIsLoading(true);
      const data = await apiService.getApiWithParameters(apiId);
      // Backend returns full nested object correctly
      setFormData(data);
    } catch (err) {
      console.error(err);
      toast.error("Failed to load API details");
      router.push("/admin/manage-apis");
    } finally {
      setIsLoading(false);
    }
  };

  // Basic Form Handlers
  const handleInputChange = (e: React.ChangeEvent<HTMLInputElement | HTMLSelectElement>) => {
    const { name, value } = e.target;
    setFormData({ ...formData, [name]: value });
  };

  // Parameter Handlers
  const addParameter = () => {
    setFormData({
      ...formData,
      parameters: [
        ...formData.parameters,
        { name: "", type: "string", isRequired: true, childParameters: [] },
      ],
    });
  };

  const removeParameter = (paramIndex: number) => {
    const newParams = [...formData.parameters];
    newParams.splice(paramIndex, 1);
    setFormData({ ...formData, parameters: newParams });
  };

  const updateParameter = (paramIndex: number, field: keyof Parameter, value: any) => {
    const newParams = [...formData.parameters];
    newParams[paramIndex] = { ...newParams[paramIndex], [field]: value } as Parameter;
    setFormData({ ...formData, parameters: newParams });
  };

  // Child Parameter Handlers
  const addChildParameter = (paramIndex: number) => {
    const newParams = [...formData.parameters];
    newParams[paramIndex].childParameters.push({
      name: "",
      type: "string",
      isRequired: true,
    });
    setFormData({ ...formData, parameters: newParams });
  };

  const removeChildParameter = (paramIndex: number, childIndex: number) => {
    const newParams = [...formData.parameters];
    newParams[paramIndex].childParameters.splice(childIndex, 1);
    setFormData({ ...formData, parameters: newParams });
  };

  const updateChildParameter = (
    paramIndex: number,
    childIndex: number,
    field: keyof ChildParameter,
    value: any
  ) => {
    const newParams = [...formData.parameters];
    newParams[paramIndex].childParameters[childIndex] = {
      ...newParams[paramIndex].childParameters[childIndex],
      [field]: value,
    };
    setFormData({ ...formData, parameters: newParams });
  };

  const handleSubmit = async (e: React.FormEvent) => {
    e.preventDefault();
    setIsSubmitting(true);
    
    try {
      // Create a payload ignoring the top `id` if needed, but PUT mostly requires `id` in path.
      // We pass the full formData which includes the generated properties from fetching.
      await apiService.updateApiWithParameters(apiId, formData);
      toast.success("API successfully updated!");
      router.push("/admin/manage-apis");
    } catch (error: any) {
      console.error(error);
      toast.error(error?.response?.data?.message || "Failed to update API");
    } finally {
      setIsSubmitting(false);
    }
  };

  if (isLoading) {
    return (
      <div className={styles.container} style={{ textAlign: 'center', marginTop: '50px' }}>
        <p>Loading API data...</p>
      </div>
    );
  }

  return (
    <VerifyUserWrapper userrole="admin"> 
    <div className={styles.container}>
      <h1 className={styles.title}>Edit API</h1>
      
      <form onSubmit={handleSubmit} className={styles.card}>
        <div className={styles.row}>
          <div className={styles.formGroup} style={{ flex: 1 }}>
            <label className={styles.label}>Title</label>
            <input
              type="text"
              name="title"
              value={formData.title}
              onChange={handleInputChange}
              className={styles.input}
              placeholder="e.g. custTrn"
              required
            />
          </div>
          
          <div className={styles.formGroup} style={{ flex: 1 }}>
            <label className={styles.label}>Method</label>
            <select
              name="method"
              value={formData.method}
              onChange={handleInputChange}
              className={styles.select}
            >
              <option value="GET">GET</option>
              <option value="POST">POST</option>
              <option value="PUT">PUT</option>
              <option value="DELETE">DELETE</option>
            </select>
          </div>
        </div>

        <div className={styles.row}>
          <div className={styles.formGroup} style={{ flex: 1 }}>
            <label className={styles.label}>Resource (Endpoint)</label>
            <input
              type="text"
              name="resource"
              value={formData.resource}
              onChange={handleInputChange}
              className={styles.input}
              placeholder="e.g. /cash/custtrn"
              required
            />
          </div>
          
          <div className={styles.formGroup} style={{ flex: 1 }}>
            <label className={styles.label}>API Key</label>
            <input
              type="text"
              name="apiKey"
              value={formData.apiKey}
              onChange={handleInputChange}
              className={styles.input}
              placeholder="e.g. asa112424asas"
              required
            />
          </div>
        </div>

        <div className={styles.sectionTitle}>
          <span>Parameters</span>
          <button 
            type="button" 
            onClick={addParameter} 
            className={`${styles.button} ${styles.secondaryButton}`}
          >
            + Add Parameter
          </button>
        </div>

        {formData.parameters.map((param, pIndex) => (
          <div key={pIndex} className={styles.parameterCard}>
            <div className={styles.parameterHeader}>
              <span>Parameter {pIndex + 1}</span>
              <button 
                type="button" 
                onClick={() => removeParameter(pIndex)} 
                className={`${styles.button} ${styles.dangerButton}`}
              >
                Remove
              </button>
            </div>
            
            <div className={styles.row}>
              <div className={styles.col}>
                <label className={styles.label}>Name</label>
                <input
                  type="text"
                  value={param.name}
                  onChange={(e) => updateParameter(pIndex, "name", e.target.value)}
                  className={styles.input}
                  placeholder="Param Name"
                  required
                />
              </div>
              <div className={styles.col}>
                <label className={styles.label}>Type</label>
                <select
                  value={param.type}
                  onChange={(e) => updateParameter(pIndex, "type", e.target.value)}
                  className={styles.select}
                >
                  <option value="string">String</option>
                  <option value="int">Integer</option>
                  <option value="boolean">Boolean</option>
                  <option value="object">Object</option>
                  <option value="array">Array</option>
                </select>
              </div>
              <div className={styles.col} style={{ justifyContent: 'center' }}>
                <label className={styles.checkboxContainer}>
                  <input
                    type="checkbox"
                    checked={param.isRequired}
                    onChange={(e) => updateParameter(pIndex, "isRequired", e.target.checked)}
                    className={styles.checkbox}
                  />
                  <span className={styles.label} style={{ marginBottom: 0 }}>Is Required?</span>
                </label>
              </div>
            </div>

            <div className={styles.childParameterSection}>
              <div className={styles.childParameterTitle}>
                <span>Child Parameters</span>
                <button 
                  type="button" 
                  onClick={() => addChildParameter(pIndex)} 
                  className={`${styles.button} ${styles.secondaryButton}`}
                  style={{ padding: '0.4rem 0.8rem', fontSize: '0.85rem' }}
                >
                  + Add Child
                </button>
              </div>

              {param.childParameters.map((child, cIndex) => (
                <div key={cIndex} className={styles.childParameterRow}>
                  <div className={styles.col}>
                    <input
                      type="text"
                      value={child.name}
                      onChange={(e) => updateChildParameter(pIndex, cIndex, "name", e.target.value)}
                      className={styles.input}
                      placeholder="Child Name"
                      required
                    />
                  </div>
                  <div className={styles.col}>
                    <select
                      value={child.type}
                      onChange={(e) => updateChildParameter(pIndex, cIndex, "type", e.target.value)}
                      className={styles.select}
                    >
                      <option value="string">String</option>
                      <option value="int">Integer</option>
                      <option value="boolean">Boolean</option>
                    </select>
                  </div>
                  <div className={styles.col} style={{ justifyContent: 'center', marginTop: '10px' }}>
                    <label className={styles.checkboxContainer}>
                      <input
                        type="checkbox"
                        checked={child.isRequired}
                        onChange={(e) => updateChildParameter(pIndex, cIndex, "isRequired", e.target.checked)}
                        className={styles.checkbox}
                      />
                      <span className={styles.label} style={{ marginBottom: 0 }}>Required</span>
                    </label>
                  </div>
                  <button 
                    type="button" 
                    onClick={() => removeChildParameter(pIndex, cIndex)} 
                    className={`${styles.button} ${styles.dangerButton}`}
                    style={{ padding: '0.6rem', marginTop: '4px' }}
                  >
                    X
                  </button>
                </div>
              ))}
              
              {param.childParameters.length === 0 && (
                <p style={{ color: '#888', fontSize: '0.9rem', fontStyle: 'italic' }}>
                  No child parameters specified.
                </p>
              )}
            </div>
          </div>
        ))}

        <div className={styles.submitSection}>
          <button 
            type="submit" 
            className={`${styles.button} ${styles.primaryButton}`}
            disabled={isSubmitting}
          >
            {isSubmitting ? "Updating..." : "Update API"}
          </button>
        </div>
      </form>
    </div>
    </VerifyUserWrapper>
  );
}
