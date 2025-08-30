using Microsoft.EntityFrameworkCore;
using Biblioteca.Models;


namespace Biblioteca.Data;

public class AppDbContext: DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }
    public DbSet<AutorModel> Autores { get; set; }
    public DbSet<LibrosModel> Libros { get; set; }
    public DbSet<EjemplarModel> Ejemplares { get; set; }
    public DbSet<UsuarioModel> Usuarios { get; set; }
    public DbSet<PrestamosModel> Prestamos { get; set; }
    protected override void OnModelCreating(ModelBuilder mb)
    {
        base.OnModelCreating(mb);

        mb.Entity<LibrosModel>()
          .HasOne<AutorModel>()
          .WithMany()
          .HasForeignKey(l => l.AutorId)
          .OnDelete(DeleteBehavior.Restrict);

        mb.Entity<EjemplarModel>()
          .HasOne<LibrosModel>()
          .WithMany()
          .HasForeignKey(e => e.LibroId)
          .OnDelete(DeleteBehavior.Restrict);

        mb.Entity<PrestamosModel>()
          .HasOne<UsuarioModel>()
          .WithMany()
          .HasForeignKey(p => p.UsuarioId)
          .OnDelete(DeleteBehavior.Restrict);

        mb.Entity<PrestamosModel>()
          .HasOne<EjemplarModel>()
          .WithMany()
          .HasForeignKey(p => p.EjemplarId)
          .OnDelete(DeleteBehavior.Restrict);

        mb.Entity<LibrosModel>().HasIndex(l => l.ISBN).IsUnique();
        mb.Entity<EjemplarModel>().HasIndex(e => e.CodigoUnico).IsUnique();
        mb.Entity<UsuarioModel>().HasIndex(u => u.Email).IsUnique();
    }


}
