import axios from 'axios';

/**
 * Em dev, o storefront roda em http://{loja}.localhost:5173 e a API em
 * http://{loja}.localhost:5000 — mantendo o subdomínio no Host da API, que é
 * como o backend resolve o tenant. Em produção, defina VITE_API_URL.
 */
const apiPort = import.meta.env.VITE_API_PORT ?? '5000';
const baseURL =
  import.meta.env.VITE_API_URL ??
  `${window.location.protocol}//${window.location.hostname}:${apiPort}`;

export const api = axios.create({ baseURL });

export interface Product {
  id: string;
  name: string;
  description: string | null;
  price: number;
  imagePath: string | null;
  stockQuantity: number;
}

export async function fetchProducts(): Promise<Product[]> {
  const { data } = await api.get<Product[]>('/api/products');
  return data;
}

export async function fetchCurrentTenant() {
  const { data } = await api.get('/api/tenant/current');
  return data as { tenantId: string | null; resolved: boolean };
}
