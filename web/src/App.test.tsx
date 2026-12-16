import { afterEach, test, expect, vi } from "vitest";
import { render, screen, cleanup } from "@testing-library/react";
import userEvent from "@testing-library/user-event";
import { MemoryRouter } from "react-router-dom";
import { App } from "./App";
import { cartReducer } from "./cart";
const product = { id: "p1", name: "Café", price: 12 };
afterEach(() => {
  cleanup();
  vi.unstubAllGlobals();
});
function setup(path = "/") {
  const request = vi.fn();
  vi.stubGlobal("fetch", request);
  const user = userEvent.setup();
  return {
    request,
    user,
    open: () =>
      render(
        <MemoryRouter initialEntries={[path]}>
          <App />
        </MemoryRouter>,
      ),
    click: async (text: string) => user.click(await screen.findByText(text)),
  };
}
test("removing the final unit does not mutate the previous state", () => {
  const previous = [{ ...product, quantity: 1 }];
  expect(cartReducer(previous, { type: "change", product, delta: -1 })).toEqual(
    [],
  );
  expect(previous[0].quantity).toBe(1);
});
test("invalid input never reaches the API and a successful creation needs no response body", async () => {
  const { user, request, open, click } = setup("/novo");
  open();
  await click("Salvar produto");
  await screen.findByText("Informe um nome.");
  expect(request).not.toHaveBeenCalled();
  request
    .mockResolvedValueOnce(new Response(null, { status: 201 }))
    .mockResolvedValueOnce(Response.json([product]));
  await user.type(screen.getByLabelText("Nome"), "Café");
  await user.type(screen.getByLabelText("Preço (R$)"), "12");
  await user.type(screen.getByLabelText("Estoque"), "3");
  await click("Salvar produto");
  await screen.findByText("Café");
  expect(JSON.parse(request.mock.calls[0][1].body)).toEqual({
    name: "Café",
    price: 12,
    stock: 3,
  });
});
test("catalog recovers from API failure", async () => {
  const { request, open, click } = setup();
  request
    .mockResolvedValueOnce(new Response(null, { status: 503 }))
    .mockResolvedValueOnce(Response.json([]));
  open();
  await click("Tentar novamente");
  await screen.findByText("Abra sua loja");
});
test("payment retry reuses the same key and order", async () => {
  const { request, open, click } = setup();
  request
    .mockResolvedValueOnce(Response.json([product]))
    .mockResolvedValueOnce(Response.json({ id: "o1" }))
    .mockRejectedValueOnce(new Error("Offline"))
    .mockResolvedValueOnce(Response.json({ status: "Paid" }));
  open();
  await click("+ Adicionar");
  await click("Pedido (1)");
  await click("Criar pedido");
  await click("Simular pagamento");
  await click("Repetir pagamento");
  await screen.findByText("Pagamento aprovado");
  expect(request.mock.calls.map(([url]) => url)).toEqual([
    "/api/products",
    "/api/orders",
    "/api/orders/o1/pay",
    "/api/orders/o1/pay",
  ]);
  expect(JSON.parse(request.mock.calls[1][1].body)).toEqual({
    lines: [{ productId: "p1", quantity: 1 }],
  });
  const key = request.mock.calls[2][1].headers["Idempotency-Key"];
  expect(key).toBeTruthy();
  expect(request.mock.calls[3][1].headers["Idempotency-Key"]).toBe(key);
});
