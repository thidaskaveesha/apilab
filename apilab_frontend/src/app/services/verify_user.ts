import axiosClient from "./axiosClient";

export const userService = {
  VerifyUser: async (username: string, jwtToken: string, userrole: string) => {
    const response = await axiosClient.post("/VerifyUser/verify", {
        username,
        jwtToken,
        userrole
    });
    return response.data;
  },
  
}