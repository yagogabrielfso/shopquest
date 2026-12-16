# ShopQuest • Laboratório de frontend

Use Node 22.12+ e SDK .NET 11. Em dois terminais, comece na raiz do repositório.

```sh
dotnet run --project src/ShopQuest.Api --no-launch-profile --urls http://127.0.0.1:5194
```

```sh
cd web
npm ci
npm run dev
```

Abra o endereço do Vite. Cadastre Café por 12,50 e estoque 5. Adicione duas unidades. Em DevTools → Network filtre por /api e crie o pedido. Veja que o navegador manda só identificador e quantidade. Simule o pagamento e compare as respostas. O proxy de desenvolvimento remove /api. Para outra porta, configure SHOPQUEST_API antes de iniciar o Vite.

## Treino para a entrevista

Faça uma mudança por vez. Antes de abrir a implementação, tente escrever um teste em src/App.test.tsx que falhe pelo motivo esperado. Rode npm test, implemente, rode de novo e finalize com npm run build. Para treinar a explicação, grave uma resposta de um minuto por etapa.

1. **JavaScript e TypeScript** — Em src/money.js observe Intl.NumberFormat. Em src/api.ts compare Draft e Product. Escreva uma função tipada para calcular subtotais em centavos. Teste 3 × R$ 0,10. Por que o tipo Promise<Product[]> sozinho não valida o JSON recebido?
2. **Componentes e props** — Em src/Catalog.tsx encontre ProductCard. Extraia o controle de quantidade de App.tsx para um componente com props de valor, callbacks e estado desabilitado. Teste pelo nome acessível do botão. Quem é dono da quantidade?
3. **Estado** — Refaça cartReducer em um arquivo de treino sem consultar o original. Adicionar duas vezes deve gerar uma linha com quantidade 2. Remover a última unidade deve excluir a linha sem alterar o array anterior. Por que calcular o total durante o render?
4. **Hooks e REST** — Em useCatalog simule HTTP 503 e depois uma lista vazia. Explique a limpeza de useEffect e o AbortController. Adicione ordenação por preço sem alterar o array recebido. Como evitar que uma resposta antiga sobrescreva uma nova?
5. **React Hook Form** — Adicione validação de nome com três caracteres após trim. Verifique que dois espaços e uma letra mostram uma mensagem e não disparam POST. Compare valueAsNumber com o valor bruto do input.
6. **React Router** — Crie /produto/:id com useParams, usando a listagem existente. Teste acesso direto com MemoryRouter e ID inexistente. Evite inventar GET /products/:id, que a API ainda não expõe.
7. **Vitest e Testing Library** — Cubra PaymentDeclined em um teste separado. Uma recusa com HTTP 200 é um resultado de negócio. Uma falha de rede tem resultado incerto. Mostre qual cenário permite repetir a tentativa com a mesma chave.

## Ensaio de cinco minutos

- Demonstre cadastro, busca, carrinho, pedido e pagamento em tela estreita.
- Mostre no teste de retry que houve um POST de pedido e duas chamadas de pagamento com a mesma chave.
- Explique uma limitação e desenhe a melhoria. A criação de pedido ainda não tem chave de idempotência. Após uma resposta perdida, repetir a criação pode duplicar pedidos. O servidor também documenta uma limitação de concorrência no pagamento.

O carrinho, a chave e o pedido ficam em memória enquanto a página está aberta. Recarregar perde esses dados. O backend em memória perde seus registros ao reiniciar. A interface assume BRL e duas casas decimais. O pagamento é simulado. Um deploy do build precisa de proxy para /api e fallback de rotas para index.html.
