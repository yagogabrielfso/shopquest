import type { Line, Product } from "./api";
type Action =
  { type: "clear" } | { type: "change"; product: Product; delta: 1 | -1 };
export function cartReducer(cart: Line[], action: Action): Line[] {
  if (action.type === "clear") return [];
  const { product, delta } = action;
  const found = cart.some((item) => item.id === product.id);
  if (!found)
    return delta === 1 ? [...cart, { ...product, quantity: 1 }] : cart;
  return cart
    .map((item) =>
      item.id === product.id
        ? { ...item, quantity: item.quantity + delta }
        : item,
    )
    .filter((item) => item.quantity > 0);
}
