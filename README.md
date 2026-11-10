# SistemaVendas – TDE Banco de Dados Relacional (.NET MAUI)

## Como rodar
Requisitos: Visual Studio 2022 (17.13+) ou 2026, com a carga de trabalho
".NET Multi-platform App UI" e o SDK .NET 9.

1. Extraia o zip e abra `SistemaVendas.slnx`.
2. Aguarde o restore dos pacotes NuGet (automático).
3. Escolha o destino "Windows Machine" ou um emulador Android e pressione F5.

## Estrutura
- Models: Cliente, Produto, Compra, ItemCompra (modelo lógico do enunciado, com FKs)
- Data/Banco.cs: conexão única, cria as 4 tabelas, ativa foreign_keys
- Services: regras e validações de back-end (lançam RegraException)
- Views: menu, listas com busca e formulários de cadastro

## Requisitos atendidos
1. Menu principal com Cadastro de Clientes, Cadastro de Produtos e Compra.
2. Validações no back-end (Services) antes de acessar o banco:
   - Cliente: nome 3–50, RG numérico até 10 dígitos e único, telefone com DDD (10–11 dígitos, até 14 caracteres)
   - Produto: nome/tipo 2–50, preço > 0 com até 2 casas, estoque ≥ 0, nome+tipo único
   - Compra: cliente existente, data não futura, ao menos 1 item, total calculado pelos itens
   - Item: produto existente, quantidade > 0, estoque suficiente, sem produto repetido na compra
   - Exclusões respeitam integridade (cliente/produto com compras não podem ser excluídos)
3. CRUD completo nas 4 tabelas:
   - Cliente e Produto: listar/buscar, incluir, alterar, excluir
   - Compra: listar, incluir (com itens, em transação), alterar cliente/data, excluir (devolve estoque)
   - ItemCompra: incluir, alterar, excluir dentro da compra; estoque e ValorTotal atualizados em transação
