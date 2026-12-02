# Apresentação do Sistema de Controle de Estoque

O sistema organiza produtos de uma loja por categoria. No painel inicial, mostre os totais de categorias, produtos, unidades e o valor do estoque. Esse valor é a soma do preço multiplicado pela quantidade de cada produto. O painel destaca produtos com até cinco unidades.

## Demonstração

1. Cadastre uma categoria, como Informática.
2. Cadastre um produto, como Teclado USB, e selecione Informática no formulário.
3. Abra a listagem e mostre o nome da categoria ao lado do produto.
4. Edite a quantidade para quatro e veja o produto na lista de estoque baixo.
5. Tente excluir a categoria enquanto houver um produto associado. O sistema informa o motivo do bloqueio.
6. Use a API para listar ou editar o produto e confira a alteração pela interface.

## As quatro camadas

| Projeto | Responsabilidade |
|---|---|
| Domain | Define Categoria, Produto, os contratos dos repositórios e as exceções de negócio. É independente dos outros projetos. |
| Application | Os serviços aplicam as regras de negócio antes de gravar ou excluir dados. |
| Infrastructure | Os repositórios usam EF Core para consultar e gravar no PostgreSQL. O DbContext define as tabelas e o relacionamento. |
| Web | Recebe as requisições, processa os formulários MVC, renderiza as páginas Razor e responde em JSON na API. |

## Banco de dados e regras

Uma categoria pode ter vários produtos. Cada produto pertence a uma categoria, identificada pela chave estrangeira `CategoriaId`. O repositório usa `Include` para carregar o nome da categoria na listagem. O EF Core usa as entidades e os mapeamentos para definir o esquema. A migration Code-First registra o histórico da estrutura do PostgreSQL.

Os serviços impedem a exclusão de categorias em uso, recusam categoria inexistente, preço inválido e quantidade negativa. A categoria precisa de uma data de cadastro válida que não esteja no futuro. Os formulários MVC validam tokens antifalsificação nos envios.

## API REST

A rota `/api/produtos` permite listar com GET e cadastrar com POST. Acrescente o ID à rota para consultar com GET, editar com PUT ou excluir com DELETE. O cadastro retorna 201 e o endereço do novo produto. Operações bem-sucedidas de consulta, edição e exclusão retornam 200. Dados inválidos retornam 400 e produto inexistente retorna 404. O README contém exemplos de JSON.
