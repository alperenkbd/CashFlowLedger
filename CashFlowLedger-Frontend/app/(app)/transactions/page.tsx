"use client";

import { useEffect, useState } from "react";
import styled from "styled-components";
import { apiRequest, errorMessage, TransactionResponse } from "@/lib/api";
import { formatMoney } from "@/lib/format";

const DIRECTION_LABELS: Record<string, string> = {
  Incoming: "Gelen",
  Outgoing: "Giden",
};

const STATUS_LABELS: Record<string, string> = {
  Pending: "Beklemede",
  Completed: "Tamamlandı",
  Failed: "Başarısız",
};

export default function TransactionsPage() {
  const [transactions, setTransactions] = useState<TransactionResponse[] | null>(null);
  const [error, setError] = useState("");

  useEffect(() => {
    apiRequest<TransactionResponse[]>("/api/transactions")
      .then(setTransactions)
      .catch((err) => setError(errorMessage(err)));
  }, []);

  if (error) {
    return <ErrorText>{error}</ErrorText>;
  }

  if (!transactions) {
    return <Muted>Yükleniyor...</Muted>;
  }

  return (
    <>
      <Title>İşlemler</Title>
      {transactions.length === 0 ? (
        <Muted>Henüz işlem yok.</Muted>
      ) : (
        <List>
          {transactions.map((transaction) => {
            const incoming = transaction.direction === "Incoming";
            const signedAmount = incoming ? transaction.amount : -transaction.amount;
            const counterparty = incoming ? transaction.sourceAccountNumber : transaction.targetAccountNumber;
            const date = new Date(transaction.createdAt).toLocaleString("tr-TR", {
              dateStyle: "short",
              timeStyle: "short",
            });

            return (
              <Item key={transaction.transactionId}>
                <Row>
                  <Label>{date}</Label>
                  <Amount>{formatMoney(signedAmount, "TRY")}</Amount>
                </Row>
                <Row>
                  <Label>{DIRECTION_LABELS[transaction.direction] ?? transaction.direction}</Label>
                  <Value>{counterparty}</Value>
                </Row>
                {transaction.description && (
                  <Row>
                    <Label>Açıklama</Label>
                    <Value>{transaction.description}</Value>
                  </Row>
                )}
                <Row>
                  <Label>Transfer sonrası kalan bakiye</Label>
                  <Value>{formatMoney(transaction.balanceAfter, "TRY")}</Value>
                </Row>
                <Row>
                  <Label>Durum</Label>
                  <Value>{STATUS_LABELS[transaction.status] ?? transaction.status}</Value>
                </Row>
              </Item>
            );
          })}
        </List>
      )}
    </>
  );
}

const Title = styled.h1`
  margin: 0 0 24px;
  font-size: 24px;
`;

const List = styled.div`
  display: flex;
  flex-direction: column;
  gap: 12px;
`;

const Item = styled.div`
  padding: 4px 20px;
  border: 1px solid #e5e7eb;
  border-radius: 12px;
`;

const Row = styled.div`
  display: flex;
  justify-content: space-between;
  gap: 16px;
  padding: 10px 0;

  & + & {
    border-top: 1px solid #e5e7eb;
  }
`;

const Label = styled.span`
  font-size: 14px;
  color: #6b7280;
`;

const Value = styled.span`
  font-size: 15px;
  text-align: right;
  word-break: break-all;
`;

const Amount = styled.span`
  font-size: 16px;
  font-weight: 600;
`;

const Muted = styled.p`
  margin: 0;
  color: #6b7280;
`;

const ErrorText = styled.p`
  margin: 0;
  color: #b42318;
`;
