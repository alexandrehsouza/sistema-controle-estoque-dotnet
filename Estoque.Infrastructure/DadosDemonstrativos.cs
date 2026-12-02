using Estoque.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace Estoque.Infrastructure;

public static class DadosDemonstrativos
{
    private static readonly (string Categoria, (string Nome, decimal Preco, int Quantidade)[] Produtos)[] Catalogo =
    [
        ("Informática", [("Teclado Aurora", 89.90m, 14), ("Mouse Horizonte", 54.90m, 3)]),
        ("Papelaria", [("Caderno Nebulosa", 24.50m, 20), ("Caneta Prisma", 4.90m, 0)]),
        ("Organização", [("Caixa Órbita", 36.90m, 5), ("Organizador Delta", 42.00m, 12)])
    ];

    public static async Task<(int Categorias, int Produtos)> CarregarAsync(EstoqueDbContext db)
    {
        var categoriasCriadas = 0;
        var produtosCriados = 0;

        await using var transacao = await db.Database.BeginTransactionAsync();
        // Serializa a conferência e a inserção, inclusive quando a carga roda em dois processos.
        await db.Database.ExecuteSqlRawAsync(
            """LOCK TABLE "Categorias", "Produtos" IN SHARE ROW EXCLUSIVE MODE""");

        var categorias = await db.Categorias
            .AsNoTracking()
            .OrderBy(categoria => categoria.Id)
            .ToListAsync();
        var compararNome = StringComparer.OrdinalIgnoreCase;

        foreach (var (nome, produtos) in Catalogo)
        {
            var categoria = categorias.Find(item => compararNome.Equals(item.Nome.Trim(), nome));
            var nomesExistentes = new HashSet<string>(compararNome);

            if (categoria is null)
            {
                categoria = new Categoria
                {
                    Nome = nome,
                    Descricao = "Categoria do catálogo demonstrativo.",
                    DataCadastro = DateTime.Today
                };
                db.Categorias.Add(categoria);
                categoriasCriadas++;
            }
            else
            {
                var nomes = await db.Produtos
                    .Where(produto => produto.CategoriaId == categoria.Id)
                    .Select(produto => produto.Nome)
                    .ToListAsync();
                nomesExistentes.UnionWith(nomes.Select(item => item.Trim()));
            }

            foreach (var (nomeProduto, preco, quantidade) in produtos)
            {
                if (!nomesExistentes.Add(nomeProduto))
                    continue;

                db.Produtos.Add(new Produto
                {
                    Nome = nomeProduto,
                    Preco = preco,
                    Quantidade = quantidade,
                    CategoriaId = categoria.Id,
                    Categoria = db.Entry(categoria).State == EntityState.Added ? categoria : null
                });
                produtosCriados++;
            }
        }

        await db.SaveChangesAsync();
        await transacao.CommitAsync();
        return (categoriasCriadas, produtosCriados);
    }
}
