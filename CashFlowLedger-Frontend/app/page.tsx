"use client";

import { useEffect } from "react";
import { useRouter } from "next/navigation";
import { clearToken, useToken } from "@/lib/auth";
import styled from "styled-components";

export default function HomePage() {
  const router = useRouter();
  const token = useToken();

  useEffect(() => {
    if (token === null) {
      router.replace("/login");
    }
  }, [token, router]);

  if (!token) {
    return null;
  }

  function logout() {
    clearToken();
    router.replace("/login");
  }

  return (
    <Page>
      <Title>Hoş geldiniz</Title>
      <LogoutButton type="button" onClick={logout}>
        Çıkış yap
      </LogoutButton>
    </Page>
  );
}

const Page = styled.div`
  min-height: 100vh;
  display: flex;
  flex-direction: column;
  align-items: center;
  justify-content: center;
  gap: 24px;
  padding: 24px 16px;
`;

const Title = styled.h1`
  margin: 0;
  font-size: 24px;
  text-align: center;
`;

const LogoutButton = styled.button`
  padding: 12px 24px;
  font-size: 16px;
  font-weight: 600;
  color: #ffffff;
  background: #163300;
  border: none;
  border-radius: 8px;
  cursor: pointer;
`;
