export type Product = { id: string; name: string; price: number };
export type Draft = Omit<Product, "id"> & { stock: number };
export type Line = Product & { quantity: number };

async function request(path: string, init?: RequestInit) {
  const res = await fetch("/api" + path, init);
  if (!res.ok) {
    const problem = await res.json().catch(() => null);
    throw new Error(problem?.detail || "Falha na API (" + res.status + ")");
  }
  return res;
}
function post(path: string, data: unknown) {
  return request(path, {
    method: "POST",
    headers: { "Content-Type": "application/json" },
    body: JSON.stringify(data),
  });
}
export const api = {
  async list(signal: AbortSignal): Promise<Product[]> {
    const rows: unknown = await (await request("/products", { signal })).json();
    if (!Array.isArray(rows) || !rows.every(p => p && typeof p.id === "string" &&
      typeof p.name === "string" && typeof p.price === "number" && Number.isFinite(p.price))) {
      throw new Error("Resposta de catálogo inválida");
    }
    return rows;
  },
  create: (draft: Draft) => post("/products", draft),
  async order(cart: Line[]): Promise<{ id: string }> {
    return (
      await post("/orders", {
        lines: cart.map(({ id, quantity }) => ({ productId: id, quantity })),
      })
    ).json();
  },
  async pay(
    id: string,
    key: string,
  ): Promise<{ status: "Paid" | "PaymentDeclined" }> {
    return (
      await request("/orders/" + id + "/pay", {
        method: "POST",
        headers: { "Idempotency-Key": key },
      })
    ).json();
  },
};
