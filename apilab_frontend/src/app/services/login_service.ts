import axiosClient from "./axiosClient";

export const loginService = {
  login: async (username: string , password: string) => {
    // We send a POST request; axios automatically handles JSON parsing
    const response = await axiosClient.post("/Auth/login", {
      username,
      password,
    });
    
    // axios puts the actual response payload inside `data`
    return response.data;
  },

  logout: () => {
    // Remove stored credentials
    document.cookie = "auth_token=; path=/; max-age=0; SameSite=Strict";
    localStorage.removeItem("userRole");
    localStorage.removeItem("username");
    window.location.href = "/";
  }
};
