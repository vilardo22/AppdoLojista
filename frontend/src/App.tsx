import { useEffect, useState } from 'react';
import { fetchProducts, fetchCurrentTenant, type Product } from './api/client';

export default function App() {
  const [products, setProducts] = useState<Product[]>([]);
  const [resolved, setResolved] = useState<boolean | null>(null);
  const [error, setError] = useState<string | null>(null);

  useEffect(() => {
    fetchCurrentTenant()
      .then((t) => setResolved(t.resolved))
      .catch(() => setResolved(false));
    fetchProducts()
      .then(setProducts)
      .catch((e) => setError(e?.message ?? 'Erro ao carregar'));
  }, []);

  return (
    <div className="mx-auto max-w-5xl p-4">
      <header className="mb-6 flex items-center justify-between">
        <h1 className="text-xl font-bold text-brand-dark">App do Lojista</h1>
        <span className="text-sm text-gray-500">
          {resolved === null ? '...' : resolved ? 'loja resolvida' : 'nenhuma loja (use um subdomínio)'}
        </span>
      </header>

      {error && <p className="text-red-600">{error}</p>}

      {products.length === 0 ? (
        <p className="text-gray-500">Nenhum produto ativo nesta loja ainda.</p>
      ) : (
        <div className="grid grid-cols-2 gap-4 md:grid-cols-3">
          {products.map((p) => (
            <div key={p.id} className="rounded-lg bg-white p-4 shadow-sm hover:shadow-md">
              <div className="aspect-square rounded bg-gray-100" />
              <h3 className="mt-2 line-clamp-2 font-bold">{p.name}</h3>
              <p className="font-bold text-brand">
                {p.price.toLocaleString('pt-BR', { style: 'currency', currency: 'BRL' })}
              </p>
              <button className="mt-2 w-full rounded-lg bg-brand py-2 text-white">Adicionar</button>
            </div>
          ))}
        </div>
      )}
    </div>
  );
}
