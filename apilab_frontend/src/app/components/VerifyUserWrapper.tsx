"use client" 
import { useEffect, useState } from "react";
import Spinner from "../components/Spinner";
import Unauthorized from "../components/Unauthorized";
import { userService } from "../services/verify_user";
import Cookies from "js-cookie"; 

interface VerifyUserProps {
  children: React.ReactNode;
  userrole: string;
}

export default function VerifyUserWrapper({ children, userrole }: VerifyUserProps) {
  const [status, setStatus] = useState<null | boolean>(null);

  useEffect(() => {
    let mounted = true;

    // get cookie value
    const username = localStorage.getItem("username");
    const jwtToken = Cookies.get("auth_token");
    console.log("Verifying user with username:", username, "and token:", jwtToken);
   

    async function verify() {
      try {
        if (!username || !jwtToken || !userrole) {
          setStatus(false);
          return;
        }

        const result = await userService.VerifyUser(username, jwtToken, userrole);
        console.log(result);
        if (mounted) setStatus(result.status);
      } catch (error) {
        if (mounted) setStatus(false);
      }
    }

    verify();

    return () => {
      mounted = false;
    };
  }, []);

  if (status === null) return <Spinner />;
  if (status === false) return <Unauthorized />;

  return <>{children}</>;
}