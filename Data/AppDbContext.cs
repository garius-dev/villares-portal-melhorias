using Microsoft.EntityFrameworkCore;
using PortalMelhorias.Helpers;
using PortalMelhorias.Models;

namespace PortalMelhorias.Data;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

    public DbSet<Usuario> Usuarios => Set<Usuario>();
    public DbSet<Melhoria> Melhorias => Set<Melhoria>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<Usuario>(e =>
        {
            e.HasIndex(u => u.Email).IsUnique();
        });

        modelBuilder.Entity<Melhoria>(e =>
        {
            e.HasOne(m => m.Usuario)
             .WithMany(u => u.Melhorias)
             .HasForeignKey(m => m.UsuarioId)
             .OnDelete(DeleteBehavior.SetNull);
        });

        // Usuário de demonstração (login: admin@portal.com / senha: 123456)
        modelBuilder.Entity<Usuario>().HasData(new Usuario
        {
            Id = 1,
            Nome = "Administrador",
            Email = "admin@portal.com",
            SenhaHash = PasswordHasher.Hash("123456")
        });
    }
}
