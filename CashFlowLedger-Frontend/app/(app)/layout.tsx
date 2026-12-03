"use client";

import { useEffect, useState } from "react";
import Link from "next/link";
import { usePathname, useRouter } from "next/navigation";
import styled from "styled-components";
import { clearToken, useToken } from "@/lib/auth";

const LINKS = [
  { href: "/", label: "Hesabım" },
  { href: "/transfer", label: "Para Gönder" },
  { href: "/transactions", label: "İşlemler" },
];

export default function AppLayout({ children }: Readonly<{ children: React.ReactNode }>) {
  const router = useRouter();
  const pathname = usePathname();
  const token = useToken();
  const [drawerOpen, setDrawerOpen] = useState(false);

  useEffect(() => {
    if (token === null) {
      router.replace("/login");
    }
  }, [token, router]);

  if (!token) {
    return null;
  }

  return (
    <Shell>
      <Drawer $open={drawerOpen}>
        {LINKS.map((link) => (
          <DrawerLink
            key={link.href}
            href={link.href}
            $active={pathname === link.href}
            onClick={() => setDrawerOpen(false)}
          >
            {link.label}
          </DrawerLink>
        ))}
      </Drawer>
      {drawerOpen && <Backdrop onClick={() => setDrawerOpen(false)} />}
      <Content>
        <Nav>
          <MenuButton type="button" aria-label="Menü" onClick={() => setDrawerOpen(true)}>
            ☰
          </MenuButton>
          <LogoutButton type="button" onClick={clearToken}>
            Çıkış
          </LogoutButton>
        </Nav>
        <Main>{children}</Main>
      </Content>
    </Shell>
  );
}

const MOBILE = "@media (max-width: 768px)";

const Shell = styled.div`
  display: flex;
  min-height: 100vh;
`;

const Drawer = styled.aside<{ $open: boolean }>`
  display: flex;
  flex-direction: column;
  gap: 4px;
  width: 220px;
  flex-shrink: 0;
  padding: 24px 12px;
  background: #ffffff;
  border-right: 1px solid #e5e7eb;

  ${MOBILE} {
    position: fixed;
    top: 0;
    bottom: 0;
    left: 0;
    z-index: 20;
    transform: translateX(${({ $open }) => ($open ? "0" : "-100%")});
    transition: transform 0.2s ease;
  }
`;

const DrawerLink = styled(Link)<{ $active: boolean }>`
  padding: 10px 12px;
  font-size: 15px;
  font-weight: ${({ $active }) => ($active ? 600 : 400)};
  color: ${({ $active }) => ($active ? "#163300" : "#6b7280")};
  background: ${({ $active }) => ($active ? "#f1f5ef" : "transparent")};
  border-radius: 8px;
  text-decoration: none;
`;

const Backdrop = styled.div`
  display: none;

  ${MOBILE} {
    display: block;
    position: fixed;
    inset: 0;
    z-index: 10;
    background: rgba(0, 0, 0, 0.3);
  }
`;

const Content = styled.div`
  flex: 1;
  min-width: 0;
`;

const Nav = styled.nav`
  display: flex;
  align-items: center;
  padding: 16px 24px;
  border-bottom: 1px solid #e5e7eb;
`;

const MenuButton = styled.button`
  display: none;
  padding: 0;
  font-size: 20px;
  color: #1f2933;
  background: none;
  border: none;
  cursor: pointer;

  ${MOBILE} {
    display: block;
  }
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
