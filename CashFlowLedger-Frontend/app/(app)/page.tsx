"use client";

import { useEffect, useState } from "react";
import styled from "styled-components";
import { AccountResponse, apiRequest, errorMessage } from "@/lib/api";
import { formatMoney } from "@/lib/format";

const STATUS_LABELS: Record<string, string> = {
  Active: "Aktif",
  Passive: "Pasif",
};

export default function AccountPage() {
  const [account, setAccount] = useState<AccountResponse | null>(null);
  const [error, setError] = useState("");

  useEffect(() => {
    apiRequest<AccountResponse[]>("/api/accounts/me")
      .then((accounts) => {
        if (accounts.length === 0) {
          setError("Hesap bulunamadı.");
          return;
        }
        setAccount(accounts[0]);
      })
      .catch((err) => setError(errorMessage(err)));
  }, []);

  if (error) {
    return <ErrorText>{error}</ErrorText>;
  }

  if (!account) {
    return <Muted>Yükleniyor...</Muted>;
  }

  return (
    <>
      <Title>Hesabım</Title>
      <Card>
        <Label>Bakiye</Label>
        <Balance>{formatMoney(account.balance, account.currency)}</Balance>
        <Row>
          <Label>Ad soyad</Label>
          <Value>{account.fullName}</Value>
        </Row>
        <Row>
          <Label>Hesap no</Label>
          <Value>{account.accountNumber}</Value>
        </Row>
        <Row>
          <Label>Durum</Label>
          <Value>{STATUS_LABELS[account.status] ?? account.status}</Value>
        </Row>
      </Card>
    </>
  );
}

const Title = styled.h1`
  margin: 0 0 24px;
  font-size: 24px;
`;

const Card = styled.div`
  padding: 24px;
  border: 1px solid #e5e7eb;
  border-radius: 12px;
`;

const Label = styled.span`
  font-size: 14px;
  color: #6b7280;
`;

const Balance = styled.p`
  margin: 4px 0 24px;
  font-size: 32px;
  font-weight: 600;
`;

const Row = styled.div`
  display: flex;
  justify-content: space-between;
  padding: 12px 0;
  border-top: 1px solid #e5e7eb;
`;

const Value = styled.span`
  font-size: 15px;
`;

const Muted = styled.p`
  margin: 0;
  color: #6b7280;
`;

const ErrorText = styled.p`
  margin: 0;
  color: #b42318;
`;
