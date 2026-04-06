using System;
using System.Collections.Generic;
using LojaApi.Models;
using Microsoft.EntityFrameworkCore;

namespace LojaApi.Data;

// Declara a classe principal. Representa o banco de dados na aplicação.
//      "partial" = classe pode ser dividida em mais de um arquivo.
public partial class LojaDbContext : DbContext
{
    // Construtor vazio.
    // Serve para permitir criar o DbContext sem passar configurações no início.
    // Abrir sem ligar nada ainda.
    public LojaDbContext()
    {
    }

    // Outro construtor, agora recebendo configurações prontas.
    // "DbContextOptions<LojaDbContext>" = pacote de instruções sobre como o banco deve funcionar.
    // ": base(options)" envia essas instruções para a classe DbContext, que é a base principal.
    public LojaDbContext(DbContextOptions<LojaDbContext> options)
        : base(options)
    {
    }

    // "DbSet<Produto>" = "tabela Produtos" dentro do banco.
    // "virtual" permite que o Entity Framework possa trabalhar com isso de forma mais flexível.
    // Gaveta = Produtos. Armario = Banco.
    public virtual DbSet<Produto> Produtos { get; set; }

    // Esse método é chamado quando o contexto está sendo configurado.
    // É aqui que você diz qual banco será usado e como ligar nele.
    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
#warning To protect potentially sensitive information in your connection string, you should move it out of source code. You can avoid scaffolding the connection string by using the Name= syntax to read it from configuration - see https://go.microsoft.com/fwlink/?linkid=2131148. For more guidance on storing connection strings, see https://go.microsoft.com/fwlink/?LinkId=723263.
        // Define que o banco será SQL Server.
        // A string de conexão é o "endereço" e a "chave" para entrar no banco.
        // Isso diz: conecte no LocalDB, use o banco LojaDb, e aceite a conexão local.
        => optionsBuilder.UseSqlServer("Server=(localdb)\\MSSQLLocalDB;Database=LojaDb;Trusted_Connection=True;TrustServerCertificate=True;");

    // Aqui você configura como as tabelas e colunas devem se comportar.
    // É como desenhar o mapa interno do banco.
    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        // Diz: o modelo Produto será montado com regras específicas.
        // "entity" é como o representante da tabela Produto.
        modelBuilder.Entity<Produto>(entity =>
        {
            // Define qual campo é a chave principal da tabela.
            // A chave principal é o "RG" do produto: identifica cada item de forma única.
            // HasName define o nome dessa chave no banco.
            entity.HasKey(e => e.Id).HasName("PK__Produtos__3214EC0703309F9B");

            // Define regras para a coluna Nome.
            // HasMaxLength(100) limita o texto a 100 caracteres.
            // É como dizer: essa gaveta só aceita etiquetas até certo tamanho.
            entity.Property(e => e.Nome).HasMaxLength(100);

            // Define o tipo da coluna Preco no banco.
            // decimal(10, 2) significa:
            // - até 10 números no total
            // - 2 casas depois da vírgula
            entity.Property(e => e.Preco).HasColumnType("decimal(10, 2)");
        });

        // Chama uma parte extra do mapeamento, que pode estar em outro arquivo.
        // "partial" aqui funciona como uma extensão da montagem.
        OnModelCreatingPartial(modelBuilder);
    }

    // Método parcial vazio por enquanto.
    // Ele existe para permitir ajustes em outro arquivo sem mexer neste.
    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}