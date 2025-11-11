using GestaoDeBiblioteca.Models;
using Microsoft.EntityFrameworkCore;

namespace GestaoDeBiblioteca.Data
{
    public class AppDbContext : DbContext
    {

        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

        public DbSet<Aluno> Alunos { get; set; }

        public DbSet<Categoria> Categorias { get; set; }

        public DbSet<Emprestimo> Emprestimos { get; set; }

        public DbSet<Livro> Livros { get; set; }
    }
}
