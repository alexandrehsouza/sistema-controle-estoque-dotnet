using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Metadata;
using Microsoft.EntityFrameworkCore.Migrations;
using Npgsql.EntityFrameworkCore.PostgreSQL.Metadata;
namespace Estoque.Infrastructure.Migrations;
[DbContext(typeof(EstoqueDbContext))]
[Migration("20261202000100_InitialCreate")]
public partial class InitialCreate
{
 protected override void BuildTargetModel(ModelBuilder b)
 {
  b.HasAnnotation("ProductVersion","8.0.4").HasAnnotation("Relational:MaxIdentifierLength",63);
  NpgsqlModelBuilderExtensions.UseIdentityByDefaultColumns(b);
  b.Entity("Estoque.Domain.Entities.Categoria", e=> {
   e.Property<int>("Id").ValueGeneratedOnAdd().HasColumnType("integer");
   NpgsqlPropertyBuilderExtensions.UseIdentityByDefaultColumn(e.Property<int>("Id"));
   e.Property<string>("Nome").IsRequired().HasMaxLength(100).HasColumnType("character varying(100)");
   e.Property<string>("Descricao").HasMaxLength(250).HasColumnType("character varying(250)");
   e.Property<DateTime>("DataCadastro").HasColumnType("date");
   e.HasKey("Id"); e.ToTable("Categorias");
  });
  b.Entity("Estoque.Domain.Entities.Produto", e=> {
   e.Property<int>("Id").ValueGeneratedOnAdd().HasColumnType("integer");
   NpgsqlPropertyBuilderExtensions.UseIdentityByDefaultColumn(e.Property<int>("Id"));
   e.Property<string>("Nome").IsRequired().HasMaxLength(100).HasColumnType("character varying(100)");
   e.Property<decimal>("Preco").HasPrecision(12,2).HasColumnType("numeric(12,2)");
   e.Property<int>("Quantidade").HasColumnType("integer");
   e.Property<int>("CategoriaId").HasColumnType("integer");
   e.HasKey("Id"); e.HasIndex("CategoriaId"); e.ToTable("Produtos");
  });
  b.Entity("Estoque.Domain.Entities.Produto",e=> { e.HasOne("Estoque.Domain.Entities.Categoria","Categoria").WithMany("Produtos").HasForeignKey("CategoriaId").OnDelete(DeleteBehavior.Restrict).IsRequired(); e.Navigation("Categoria"); });
  b.Entity("Estoque.Domain.Entities.Categoria",e=>e.Navigation("Produtos"));
 }
}
