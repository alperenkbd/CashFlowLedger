"use client";

import { useEffect } from "react";
import Link from "next/link";
import { usePathname, useRouter } from "next/navigation";
import styled from "styled-components";
import { clearToken, useToken } from "@/lib/auth";

export default function AppLayout({ children }: Readonly<{ children: React.ReactNode }>) {
  const router = useRouter();
  const pathname = usePathname();
  const token = useToken();

  useEffect(() => {
    if (token === null) {
      router.replace("/login");
    }
  }, [token, router]);

  if (!token) {
    return null;
  }

  return (
    <>
      <Nav>
        <NavLink href="/" $active={pathname === "/"}>
          Hesabım
        </NavLink>
        <LogoutButton type="button" onClick={clearToken}>
          Çıkış
        </LogoutButton>
      </Nav>
      <Main>{children}</Main>
    </>
  );
}

const Nav = styled.nav`
  display: flex;
  align-items: center;
  gap: 24px;
  padding: 16px 24px;
  border-bottom: 1px solid #e5e7eb;
`;

const NavLink = styled(Link)<{ $active: boolean }>`
  font-size: 15px;
  font-weight: ${({ $active }) => ($active ? 600 : 400)};
  color: ${({ $active }) => ($active ? "#163300" : "#6b7280")};
  text-decoration: none;
`;

const LogoutButton = styled.button`
  margin-left: auto;
  padding: 0;
  font-size: 15px;
  color: #6b7280;
  background: none;
  border: none;
  cursor: pointer;
`;

const Main = styled.main`
  max-width: 480px;
  margin: 0 auto;
  padding: 32px 16px;
`;
