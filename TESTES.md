# Resultados dos testes

Execução em 2 de dezembro de 2026, no Windows. Aplicação ASP.NET Core em `http://localhost:5080`, SDK .NET 8.0.428, EF Core e dotnet-ef 8.0.34, provedor Npgsql 8.0.11 e PostgreSQL 16.16. O PostgreSQL rodou no contêiner `estoque-unipam-postgres-1`, na porta 55432 do loopback.

## Compilação, banco e dependências

| Verificação | Resultado observado |
|---|---|
| `dotnet restore` e `dotnet tool restore` | Quatro projetos restaurados e ferramenta EF local disponível. |
| `dotnet build --no-restore` | Compilação concluída com 0 erros e 0 avisos. |
| `dotnet ef migrations has-pending-model-changes` | Modelo sem divergências em relação ao snapshot. |
| `dotnet ef database update` | Migration `20261202000100_InitialCreate` aplicada. A execução seguinte confirmou o banco atualizado. |
| Esquema PostgreSQL | Tabelas Categorias e Produtos, FK `CategoriaId` com `ON DELETE RESTRICT` e preço `numeric(12,2)`. |
| `dotnet list package --vulnerable --include-transitive` | A primeira análise indicou três avisos de alta severidade em dois pacotes transitivos. A análise após a atualização retornou zero pacotes vulneráveis para as fontes consultadas. |

## MVC, API e persistência

Foram verificadas 51 respostas HTTP antes do reinício, 10 depois e mais 6 para limites de texto, totalizando 67 respostas com checagens de status, HTML e JSON. Os POSTs MVC válidos usaram o token dos formulários e o cookie da mesma sessão.

| Caso executado | Evidência observada |
|---|---|
| Painel, menus, listagens e estados vazios | GET 200. O painel vazio indicou que nenhum produto estava com estoque baixo. O formulário orientou o cadastro da primeira categoria. |
| CRUD de categorias | Cadastro e edição de categoria #2 retornaram 302 e a listagem mostrou o nome atualizado. Exclusão após remover o produto retornou 302 e a listagem ficou vazia. |
| CRUD de produtos | Cadastro e edição do produto #4 retornaram 302. A listagem exibiu o nome da categoria e o preço em reais. O seletor abriu com a categoria já selecionada. A exclusão retornou 302 e o GET na API passou a 404. |
| Estoque baixo | Após editar o produto para 4 unidades a R$ 79,95, o painel exibiu o produto, a categoria e o total de R$ 319,80. |
| Exclusão de categoria em uso | A categoria continuou listada após o POST e a interface informou que havia produtos vinculados. |
| Validação MVC | Data ausente, data futura e nome vazio foram recusados. Preço negativo, quantidade negativa, categoria inexistente e ausência dos campos preço e quantidade reapresentaram o formulário com mensagens de erro. Nome com 101 caracteres e descrição com 251 também foram recusados. |
| Proteção CSRF | POST de cadastro sem token retornou 400. |
| GET da API | Listagem e consulta do produto existente retornaram 200. Consulta após exclusão retornou 404. |
| POST da API | Cadastro do produto #5 retornou 201. Seguir o `Location` retornado, `/api/Produtos/5`, retornou 200 e o ID 5. |
| Validação da API | Preço negativo, acima do limite, com três casas decimais ou ausente, quantidade negativa e categoria inexistente retornaram 400. Nome em branco, nome com 101 caracteres e PUT com preço negativo também retornaram 400. |
| PUT e DELETE da API | PUT válido retornou 200 e gravou preço e quantidade iguais a zero. DELETE retornou 200. PUT e DELETE posteriores para o mesmo ID retornaram 404. |
| Persistência | Consulta SQL juntou produto #4 e categoria #2 com preço 79,95 e quantidade 4. Depois de reiniciar a aplicação, os mesmos dados foram encontrados pelas páginas e pela API. |

## Navegador

Chrome 158.0.8127.89, automatizado com Playwright. Em 1440×900 e 390×844, as páginas de painel, listagem e cadastro carregaram, a navegação funcionou e não houve rolagem horizontal na página. A tabela em tela estreita permaneceu contida no seu próprio componente. Em 390×844, foram executados cadastro de categoria, cadastro de produto com preço decimal, edição e exclusão do produto e exclusão da categoria.

Os registros criados pela validação foram excluídos. Consulta final do PostgreSQL retornou zero categorias e zero produtos. Nesta máquina, os logs detalhados de HTTP e do navegador estão em `%LOCALAPPDATA%\Estoque-Academico`. Os exemplos para repetir os testes da API estão no [README](README.md) e em [api.http](api.http).

## Verificação final dos dados demonstrativos

Os comandos do README foram repetidos em uma cópia limpa dos arquivos versionados e em um banco PostgreSQL exclusivo de validação. A cópia usou a porta HTTP 5081 para manter a instalação principal separada. A compilação terminou com 0 erros e 0 avisos. A migration inicial foi aplicada e o EF confirmou que não havia alterações de modelo pendentes.

| Cenário | Resultado observado |
|---|---|
| Inicialização comum em banco vazio | HTTP 200 e lista da API vazia. |
| Primeira carga opcional | 3 categorias e 6 produtos inseridos. A consulta SQL encontrou 3 produtos com até 5 unidades. |
| Segunda carga | 0 categorias e 0 produtos inseridos. |
| Exibição dos exemplos | Painel HTTP 200 com os 3 produtos de estoque baixo e API com os 6 produtos. |
| Registros preexistentes e exemplo ausente | A reexecução inseriu somente o exemplo ausente. A categoria adicional e as alterações de nome, descrição, preço e quantidade foram preservadas. |
