const currency = new Intl.NumberFormat("pt-BR", {
  style: "currency",
  currency: "BRL",
});
/** @param {number} amount */
export function money(amount) {
  return currency.format(amount);
}
