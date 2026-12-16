import { useReducer, useState } from "react";
import { Link, NavLink, Routes, Route, Navigate } from "react-router-dom";
import { api, type Product } from "./api";
import { cartReducer } from "./cart";
import { money } from "./money";
import { Catalog, NewProduct, ProductDetails } from "./Catalog";

type Order = { id: string; key: string; status?: "Paid" | "PaymentDeclined" };
export function App() {
  const [cart, dispatch] = useReducer(cartReducer, []);
  const [order, setOrder] = useState<Order>();
  const [busy, setBusy] = useState(false);
  const [error, setError] = useState("");
  const count = cart.reduce((n, line) => n + line.quantity, 0);
  const total = cart.reduce(
    (n, line) => n + Math.round(line.price * 100) * line.quantity,
    0,
  );
  function change(product: Product, delta: 1 | -1) {
    setError("");
    dispatch({ type: "change", product, delta });
  }
  async function confirm() {
    if (busy) return;
    setBusy(true);
    setError("");
    try {
      if (!order) {
        const key = crypto.randomUUID();
        const { id } = await api.order(cart);
        setOrder({ id, key });
      } else {
        const { status } = await api.pay(order.id, order.key);
        setOrder({ ...order, status });
        if (status === "Paid") dispatch({ type: "clear" });
      }
    } catch (e) {
      setError(e instanceof Error ? e.message : "Falha na operação.");
    } finally {
      setBusy(false);
    }
  }
  return (
    <>
      <header>
        <nav>
          <strong>
            <b>◆</b> ShopQuest
          </strong>
          <NavLink to="/">Catálogo</NavLink>
          <NavLink to="/pedido">Pedido ({count})</NavLink>
        </nav>
      </header>
      <main>
        <small className="eyebrow">LOJA LOCAL · SIMULAÇÃO</small>
        <Routes>
          <Route path="/produto/:id" element={order || busy ? <Navigate to="/pedido" replace /> : <ProductDetails add={p => change(p, 1)} />} />
          <Route
            path="/"
            element={
              order || busy ? (
                <Navigate to="/pedido" replace />
              ) : (
                <Catalog add={(p) => change(p, 1)} />
              )
            }
          />
          <Route
            path="/novo"
            element={
              order || busy ? <Navigate to="/pedido" replace /> : <NewProduct />
            }
          />
          <Route
            path="/pedido"
            element={
              <>
                <h1>Seu pedido</h1>
                {order && <p>Pedido {order.id}</p>}
                {order?.status ? (
                  <section>
                    <h2 role="status">
                      {order.status === "Paid"
                        ? "Pagamento aprovado"
                        : "Pagamento recusado"}
                    </h2>
                    <Link to="/" onClick={() => setOrder(undefined)}>
                      Voltar ao catálogo
                    </Link>
                  </section>
                ) : !cart.length ? (
                  <section>
                    <p>Seu pedido está vazio.</p>
                    <Link to="/">Escolher produtos →</Link>
                  </section>
                ) : (
                  <>
                    {cart.map((line) => (
                      <article key={line.id}>
                        <strong>{line.name}</strong>
                        <div className="controls">
                          <button
                            disabled={!!order || busy}
                            aria-label={"Diminuir " + line.name}
                            onClick={() => change(line, -1)}
                          >
                            −
                          </button>
                          {line.quantity}
                          <button
                            disabled={!!order || busy}
                            aria-label={"Aumentar " + line.name}
                            onClick={() => change(line, 1)}
                          >
                            +
                          </button>
                        </div>
                        {money(line.price * line.quantity)}
                      </article>
                    ))}
                    <section>
                      <div className="row">
                        <strong>Total estimado</strong>
                        <strong>{money(total / 100)}</strong>
                      </div>
                      <p>
                        {order
                          ? "Pedido criado. O pagamento é simulado."
                          : "Preço e disponibilidade são validados pela API."}
                      </p>
                      {error && (
                        <p role="alert">
                          {error}{" "}
                          {!order &&
                            "Se a conexão caiu, confira o pedido antes de repetir."}
                        </p>
                      )}
                      <button disabled={busy} onClick={confirm}>
                        {busy
                          ? "Aguarde…"
                          : order
                            ? error
                              ? "Repetir pagamento"
                              : "Simular pagamento"
                            : "Criar pedido"}
                      </button>
                    </section>
                  </>
                )}
              </>
            }
          />
          <Route path="*" element={<Navigate to="/" replace />} />
        </Routes>
      </main>
    </>
  );
}
