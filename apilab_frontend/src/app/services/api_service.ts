import axiosClient from "./axiosClient";

export const apiService = {
  getApis: async () => {
    const response = await axiosClient.get("/Apis/with-parameters");
    return response.data;
  },
  
  createApiWithParameters: async (data: any) => {
    const response = await axiosClient.post("/Apis/with-parameters", data);
    return response.data;  },

  getApiWithParameters: async (id: number) => {
    const response = await axiosClient.get(`/Apis/with-parameters/${id}`);
    return response.data;
  },

  updateApiWithParameters: async (id: number, data: any) => {
    const response = await axiosClient.put(`/Apis/with-parameters/${id}`, data);
    return response.data;
  },

  deleteApi: async (id: number) => {
    const response = await axiosClient.delete(`/Apis/with-parameters/${id}`);
    return response.data;  
  },

    callApi : async (data : any) => {
        const response = await axiosClient.post(`/Apis/call-api`,data); 
        return response.data;
    }
};

