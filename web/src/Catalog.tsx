import { useEffect, useState } from "react";
import { Link, useNavigate, useParams } from "react-router-dom";
import { useForm } from "react-hook-form";
import { api, type Product, type Draft } from "./api";
import { money } from "./money";

function useCatalog() {
  const [items, setItems] = useState<Product[]>();
  const [error, setError] = useState("");
  const [revision, setRevision] = useState(0);
  useEffect(() => {
    const controller = new AbortController();
    setError("");
    api
      .list(controller.signal)
      .then((data) => {
        if (!controller.signal.aborted) setItems(data);
      })
      .catch(() => {
        if (!controller.signal.aborted)
          setError("API indisponível. Confira se o ShopQuest está rodando.");
      });
    return () => controller.abort();
  }, [revision]);
  return { items, error, retry: () => setRevision((n) => n + 1) };
}

type Add = { add: (product: Product) => void };
function ProductCard({ product, add }: Add & { product: Product }) {
  return (
    <article>
      <span className="tile" aria-hidden>
        {product.name.slice(0, 1)}
      </span>
      <div>
        <Link to={"/produto/" + encodeURIComponent(product.id)}>{product.name}</Link>
        <small>{money(product.price)}</small>
      </div>
      <button
        onClick={() => add(product)}
        aria-label={"Adicionar " + product.name}
      >
        + Adicionar
      </button>
    </article>
  );
}

export function ProductDetails({ add }: Add) {
  const { id } = useParams();
  const { items, error, retry } = useCatalog();
  const product = items?.find(item => item.id === id);
  return <section><Link to="/">← Catálogo</Link>
    {error ? <p role="alert">{error} <button onClick={retry}>Tentar novamente</button></p>
      : !items ? <p role="status">Carregando…</p>
      : product ? <><h1>{product.name}</h1><p>{money(product.price)}</p><button onClick={() => add(product)}>Adicionar ao pedido</button></>
      : <h1>Produto não encontrado</h1>}
  </section>;
}

export function Catalog({ add }: Add) {
  const { items, error, retry } = useCatalog();
  const [query, setQuery] = useState("");
  const filtered = items?.filter((p) =>
    p.name.toLowerCase().includes(query.trim().toLowerCase()),
  );
  return (
    <>
      <div className="row">
        <h1>Catálogo</h1>
        <Link className="button" to="/novo">
          + Novo produto
        </Link>
      </div>
      {error ? (
        <p role="alert">
          {error} <button onClick={retry}>Tentar novamente</button>
        </p>
      ) : !items ? (
        <p role="status">Carregando…</p>
      ) : !items.length ? (
        <section className="empty">
          <span className="tile">◇</span>
          <h2>Abra sua loja</h2>
          <p>Cadastre o primeiro produto para montar um pedido.</p>
          <Link to="/novo">Cadastrar produto →</Link>
        </section>
      ) : (
        <>
          <input
            type="search"
            aria-label="Buscar produto"
            placeholder="Buscar produto"
            value={query}
            onChange={(e) => setQuery(e.target.value)}
          />
          {filtered?.map((product) => (
            <ProductCard key={product.id} product={product} add={add} />
          ))}
          {!filtered?.length && <p>Nenhum produto encontrado.</p>}
        </>
      )}
    </>
  );
}

export function NewProduct() {
  const navigate = useNavigate();
  const {
    register,
    handleSubmit,
    setError,
    formState: { errors, isSubmitting },
  } = useForm<Draft>();
  const submit = handleSubmit(async (data) => {
    try {
      await api.create({ ...data, name: data.name.trim() });
      navigate("/");
    } catch {
      setError("root", {
        message: "Não foi possível confirmar o cadastro. Confira o catálogo.",
      });
    }
  });
  return (
    <>
      <h1>Novo produto</h1>
      <form noValidate onSubmit={submit}>
        <label>
          Nome
          <input
            {...register("name", {
              validate: (v) => !!v.trim() || "Informe um nome.",
            })}
          />
        </label>
        <label>
          Preço (R$)
          <input
            type="number"
            step="0.01"
            {...register("price", {
              valueAsNumber: true,
              validate: (v) =>
                (Number.isFinite(v) && v > 0 && +v.toFixed(2) === v) ||
                "Use um preço positivo com até duas casas decimais.",
            })}
          />
        </label>
        <label>
          Estoque
          <input
            type="number"
            {...register("stock", {
              valueAsNumber: true,
              validate: (v) =>
                (Number.isInteger(v) && v >= 0 && v <= 2147483647) ||
                "Informe um estoque inteiro não negativo.",
            })}
          />
        </label>
        {Object.entries(errors).map(([key, e]) => (
          <p role="alert" key={key}>
            {e.message}
          </p>
        ))}
        <div className="row">
          <Link to="/">Cancelar</Link>
          <button disabled={isSubmitting}>Salvar produto</button>
        </div>
      </form>
    </>
  );
}
