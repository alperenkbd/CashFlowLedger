"use client";

import { FormEvent, useEffect, useState } from "react";
import Link from "next/link";
import styled from "styled-components";
import { AccountResponse, ApiError, apiRequest, errorMessage, TransactionResponse } from "@/lib/api";
import { formatMoney } from "@/lib/format";

type Step = "amount" | "recipient" | "confirm" | "result";

const STEPS: { key: Step; label: string }[] = [
  { key: "amount", label: "Tutar" },
  { key: "recipient", label: "Alıcı" },
  { key: "confirm", label: "Onay" },
];

const AMOUNT_PATTERN = /^\d+([.,]\d{1,2})?$/;

async function fetchAccount(): Promise<AccountResponse> {
  const accounts = await apiRequest<AccountResponse[]>("/api/accounts/me");
  if (accounts.length === 0) {
    throw new ApiError("Hesap bulunamadı.", 404);
  }
  return accounts[0];
}

export default function TransferPage() {
  const [account, setAccount] = useState<AccountResponse | null>(null);
  const [loadError, setLoadError] = useState("");
  const [step, setStep] = useState<Step>("amount");
  const [amountText, setAmountText] = useState("");
  const [target, setTarget] = useState("");
  const [description, setDescription] = useState("");
  const [idempotencyKey, setIdempotencyKey] = useState("");
  const [submitting, setSubmitting] = useState(false);
  const [error, setError] = useState("");
  const [result, setResult] = useState<TransactionResponse | null>(null);

  useEffect(() => {
    fetchAccount()
      .then(setAccount)
      .catch((err) => setLoadError(errorMessage(err)));
  }, []);

  if (loadError) {
    return <ErrorText>{loadError}</ErrorText>;
  }

  if (!account) {
    return <Muted>Yükleniyor...</Muted>;
  }

  const trimmedAmount = amountText.trim();
  const amount = AMOUNT_PATTERN.test(trimmedAmount) ? Number(trimmedAmount.replace(",", ".")) : NaN;
  let amountError = "";
  if (trimmedAmount && !(amount > 0)) {
    amountError = "Geçerli bir tutar girin (en fazla 2 ondalık basamak).";
  } else if (amount > account.balance) {
    amountError = "Yetersiz bakiye.";
  }
  const amountValid = amount > 0 && !amountError;

  const trimmedTarget = target.trim();
  const recipientError = trimmedTarget === account.accountNumber ? "Kendi hesabınıza para gönderemezsiniz." : "";
  const recipientValid = trimmedTarget.length > 0 && !recipientError;

  const trimmedDescription = description.trim();
  const currentIndex = STEPS.findIndex((s) => s.key === step);

  function submitAmount(event: FormEvent<HTMLFormElement>) {
    event.preventDefault();
    if (amountValid) {
      setStep("recipient");
    }
  }

  function submitRecipient(event: FormEvent<HTMLFormElement>) {
    event.preventDefault();
    if (recipientValid) {
      setIdempotencyKey(crypto.randomUUID());
      setError("");
      setStep("confirm");
    }
  }

  async function send() {
    if (!account) {
      return;
    }
    setSubmitting(true);
    setError("");
    try {
      const response = await apiRequest<TransactionResponse>("/api/transfers", {
        method: "POST",
        headers: { "Idempotency-Key": idempotencyKey },
        body: {
          sourceAccountNumber: account.accountNumber,
          targetAccountNumber: trimmedTarget,
          amount,
          description: trimmedDescription || null,
        },
      });
      setResult(response);
      setStep("result");
    } catch (err) {
      setError(errorMessage(err));
    } finally {
      setSubmitting(false);
    }
  }

  function startNewTransfer() {
    setAmountText("");
    setTarget("");
    setDescription("");
    setResult(null);
    setError("");
    setStep("amount");
    setAccount(null);
    fetchAccount()
      .then(setAccount)
      .catch((err) => setLoadError(errorMessage(err)));
  }

  return (
    <>
      <Title>Para Gönder</Title>

      {step !== "result" && (
        <Steps>
          {STEPS.map((s, index) => (
            <StepItem key={s.key} $active={index === currentIndex} $done={index < currentIndex}>
              {index + 1} {s.label}
            </StepItem>
          ))}
        </Steps>
      )}

      {step === "amount" && (
        <Form onSubmit={submitAmount} noValidate>
          <Field>
            Gönderdiğiniz tutar
            <AmountRow>
              <Input
                inputMode="decimal"
                placeholder="0,00"
                value={amountText}
                onChange={(e) => setAmountText(e.target.value)}
                autoFocus
              />
              <Currency>{account.currency}</Currency>
            </AmountRow>
          </Field>
          <Muted>Mevcut bakiye: {formatMoney(account.balance, account.currency)}</Muted>
          {amountError && <ErrorText>{amountError}</ErrorText>}
          <Button type="submit" disabled={!amountValid}>
            Devam
          </Button>
        </Form>
      )}

      {step === "recipient" && (
        <Form onSubmit={submitRecipient} noValidate>
          <Field>
            Alıcı hesap no
            <Input
              inputMode="numeric"
              maxLength={20}
              value={target}
              onChange={(e) => setTarget(e.target.value)}
              autoFocus
            />
          </Field>
          <Field>
            Açıklama (isteğe bağlı)
            <Input maxLength={250} value={description} onChange={(e) => setDescription(e.target.value)} />
          </Field>
          {recipientError && <ErrorText>{recipientError}</ErrorText>}
          <Actions>
            <SecondaryButton type="button" onClick={() => setStep("amount")}>
              Geri
            </SecondaryButton>
            <Button type="submit" disabled={!recipientValid}>
              Devam
            </Button>
          </Actions>
        </Form>
      )}

      {step === "confirm" && (
        <Form as="div">
          <Summary>
            <Row>
              <Label>Gönderen hesap</Label>
              <Value>{account.accountNumber}</Value>
            </Row>
            <Row>
              <Label>Alıcı hesap</Label>
              <Value>{trimmedTarget}</Value>
            </Row>
            <Row>
              <Label>Tutar</Label>
              <Value>{formatMoney(amount, account.currency)}</Value>
            </Row>
            {trimmedDescription && (
              <Row>
                <Label>Açıklama</Label>
                <Value>{trimmedDescription}</Value>
              </Row>
            )}
            <Row>
              <Label>Transfer sonrası bakiye</Label>
              <Value>{formatMoney(account.balance - amount, account.currency)}</Value>
            </Row>
          </Summary>
          {error && <ErrorText>{error}</ErrorText>}
          <Actions>
            <SecondaryButton
              type="button"
              disabled={submitting}
              onClick={() => {
                setError("");
                setStep("recipient");
              }}
            >
              Geri
            </SecondaryButton>
            <Button type="button" disabled={submitting} onClick={send}>
              {submitting ? "Gönderiliyor..." : "Gönder"}
            </Button>
          </Actions>
        </Form>
      )}

      {step === "result" && result && (
        <Form as="div">
          <SuccessText>Para gönderildi</SuccessText>
          <Summary>
            <Row>
              <Label>İşlem no</Label>
              <Value>{result.transactionId}</Value>
            </Row>
            <Row>
              <Label>Tutar</Label>
              <Value>{formatMoney(result.amount, account.currency)}</Value>
            </Row>
            <Row>
              <Label>Alıcı hesap</Label>
              <Value>{result.targetAccountNumber}</Value>
            </Row>
          </Summary>
          <Actions>
            <SecondaryLink href="/transactions">İşlemlere git</SecondaryLink>
            <Button type="button" onClick={startNewTransfer}>
              Yeni transfer
            </Button>
          </Actions>
        </Form>
      )}
    </>
  );
}

const Title = styled.h1`
  margin: 0 0 24px;
  font-size: 24px;
`;

const Steps = styled.ol`
  display: flex;
  gap: 16px;
  margin: 0 0 24px;
  padding: 0;
  list-style: none;
`;

const StepItem = styled.li<{ $active: boolean; $done: boolean }>`
  font-size: 14px;
  font-weight: ${({ $active }) => ($active ? 600 : 400)};
  color: ${({ $active, $done }) => ($active || $done ? "#163300" : "#9ca3af")};
`;

const Form = styled.form`
  display: flex;
  flex-direction: column;
  gap: 16px;
`;

const Field = styled.label`
  display: flex;
  flex-direction: column;
  gap: 6px;
  font-size: 14px;
  color: #6b7280;
`;

const AmountRow = styled.div`
  display: flex;
  align-items: center;
  gap: 12px;
`;

const Input = styled.input`
  flex: 1;
  padding: 12px;
  font-size: 16px;
  color: #1f2933;
  border: 1px solid #e5e7eb;
  border-radius: 8px;

  &:focus {
    outline: 2px solid #163300;
    outline-offset: -1px;
  }
`;

const Currency = styled.span`
  font-size: 16px;
  font-weight: 600;
  color: #1f2933;
`;

const Summary = styled.div`
  padding: 8px 20px;
  border: 1px solid #e5e7eb;
  border-radius: 12px;
`;

const Row = styled.div`
  display: flex;
  justify-content: space-between;
  gap: 16px;
  padding: 12px 0;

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

const Actions = styled.div`
  display: flex;
  gap: 12px;

  & > * {
    flex: 1;
  }
`;

const Button = styled.button`
  padding: 12px;
  font-size: 16px;
  font-weight: 600;
  color: #ffffff;
  background: #163300;
  border: none;
  border-radius: 8px;
  cursor: pointer;

  &:disabled {
    opacity: 0.6;
    cursor: not-allowed;
  }
`;

const SecondaryButton = styled.button`
  padding: 12px;
  font-size: 16px;
  font-weight: 600;
  color: #163300;
  background: #ffffff;
  border: 1px solid #163300;
  border-radius: 8px;
  cursor: pointer;

  &:disabled {
    opacity: 0.6;
    cursor: not-allowed;
  }
`;

const SecondaryLink = styled(Link)`
  padding: 12px;
  font-size: 16px;
  font-weight: 600;
  text-align: center;
  color: #163300;
  background: #ffffff;
  border: 1px solid #163300;
  border-radius: 8px;
  text-decoration: none;
`;

const SuccessText = styled.p`
  margin: 0;
  font-size: 20px;
  font-weight: 600;
  color: #163300;
`;

const Muted = styled.p`
  margin: 0;
  font-size: 14px;
  color: #6b7280;
`;

const ErrorText = styled.p`
  margin: 0;
  font-size: 14px;
  color: #b42318;
`;
