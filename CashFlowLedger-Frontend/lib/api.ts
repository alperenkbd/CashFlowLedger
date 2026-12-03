import { clearToken, getToken } from "./auth";

const API_URL = process.env.NEXT_PUBLIC_API_URL ?? "http://localhost:5227";

export type AuthResponse = {
  accessToken: string;
  expiresAt: string;
};

export type AccountResponse = {
  fullName: string;
  accountNumber: string;
  currency: string;
  balance: number;
  status: string;
  createdAt: string;
};

export type TransactionResponse = {
  transactionId: string;
  sourceAccountNumber: string;
  targetAccountNumber: string;
  amount: number;
  balanceAfter: number;
  description: string | null;
  status: string;
  direction: string;
  createdAt: string;
};

export class ApiError extends Error {
  constructor(message: string, public status: number) {
    super(message);
  }
}

type RequestOptions = {
  method?: string;
  body?: unknown;
  headers?: Record<string, string>;
};

export async function apiRequest<T>(path: string, options: RequestOptions = {}): Promise<T> {
  const headers: Record<string, string> = { "Content-Type": "application/json", ...options.headers };

  const token = getToken();
  if (token) {
    headers.Authorization = `Bearer ${token}`;
  }

  let response: Response;
  try {
    response = await fetch(`${API_URL}${path}`, {
      method: options.method ?? "GET",
      headers,
      body: options.body === undefined ? undefined : JSON.stringify(options.body),
    });
  } catch {
    throw new ApiError("Sunucuya ulaşılamadı.", 0);
  }

  const data = await response.json().catch(() => null);

  if (!response.ok) {
    if (response.status === 401 && token) {
      clearToken();
    }
    throw new ApiError(extractMessage(data), response.status);
  }

  return data as T;
}

export function errorMessage(error: unknown): string {
  return error instanceof ApiError ? error.message : "Beklenmeyen bir hata oluştu.";
}

function extractMessage(data: unknown): string {
  if (data && typeof data === "object") {
    const body = data as { message?: string; errors?: Record<string, string[]> };
    if (body.message) {
      return body.message;
    }
    if (body.errors) {
      return Object.values(body.errors).flat().join(" ");
    }
  }
  return "Beklenmeyen bir hata oluştu.";
}
