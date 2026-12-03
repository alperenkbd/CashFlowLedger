"use client";

import { FormEvent, useState } from "react";
import Link from "next/link";
import { useRouter } from "next/navigation";
import { apiRequest, AuthResponse, errorMessage } from "@/lib/api";
import { setToken } from "@/lib/auth";
import styled from "styled-components";

const EMAIL_PATTERN = /^[^\s@]+@[^\s@]+\.[^\s@]+$/;

export default function RegisterPage() {
  const router = useRouter();
  const [fullName, setFullName] = useState("");
  const [email, setEmail] = useState("");
  const [password, setPassword] = useState("");
  const [error, setError] = useState("");
  const [submitting, setSubmitting] = useState(false);

  async function handleSubmit(event: FormEvent<HTMLFormElement>) {
    event.preventDefault();

    if (!fullName.trim() || !email.trim() || !password) {
      setError("Tüm alanları doldurun.");
      return;
    }
    if (!EMAIL_PATTERN.test(email.trim())) {
      setError("Geçerli bir e-posta adresi girin.");
      return;
    }
    if (password.length < 6) {
      setError("Parola en az 6 karakter olmalıdır.");
      return;
    }

    setError("");
    setSubmitting(true);
    try {
      const response = await apiRequest<AuthResponse>("/api/auth/register", {
        method: "POST",
        body: { fullName: fullName.trim(), email: email.trim(), password },
      });
      setToken(response.accessToken);
      router.replace("/");
    } catch (err) {
      setError(errorMessage(err));
      setSubmitting(false);
    }
  }

  return (
    <Page>
      <Card>
        <Title>Kayıt ol</Title>
        <Form onSubmit={handleSubmit} noValidate>
          <Field>
            Ad soyad
            <Input value={fullName} onChange={(e) => setFullName(e.target.value)} autoComplete="name" />
          </Field>
          <Field>
            E-posta
            <Input type="email" value={email} onChange={(e) => setEmail(e.target.value)} autoComplete="email" />
          </Field>
          <Field>
            Parola
            <Input
              type="password"
              value={password}
              onChange={(e) => setPassword(e.target.value)}
              autoComplete="new-password"
            />
          </Field>
          {error && <ErrorText>{error}</ErrorText>}
          <Button type="submit" disabled={submitting}>
            {submitting ? "Kayıt olunuyor..." : "Kayıt ol"}
          </Button>
        </Form>
        <Hint>
          Zaten hesabınız var mı? <Link href="/login">Giriş yapın</Link>
        </Hint>
      </Card>
    </Page>
  );
}

const Page = styled.div`
  min-height: 100vh;
  display: flex;
  align-items: center;
  justify-content: center;
  padding: 24px 16px;
`;

const Card = styled.div`
  width: 100%;
  max-width: 400px;
`;

const Title = styled.h1`
  margin: 0 0 24px;
  font-size: 24px;
  text-align: center;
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

const Input = styled.input`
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

const ErrorText = styled.p`
  margin: 0;
  font-size: 14px;
  color: #b42318;
`;

const Hint = styled.p`
  margin: 24px 0 0;
  font-size: 14px;
  text-align: center;
  color: #6b7280;

  a {
    color: #163300;
  }
`;
