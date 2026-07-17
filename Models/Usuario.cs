using System.ComponentModel.DataAnnotations;

namespace PortalMelhorias.Models;

/// <summary>
/// Usuário do portal. Para esta demonstração a senha é armazenada como hash simples.
/// </summary>
public class Usuario
{
    public int Id { get; set; }

    [Required]
    [StringLength(100)]
    public string Nome { get; set; } = string.Empty;

    [Required]
    [EmailAddress]
    [StringLength(150)]
    public string Email { get; set; } = string.Empty;

    /// <summary>Hash da senha (SHA-256 em Base64). Nunca guardar senha em texto puro.</summary>
    [Required]
    [StringLength(200)]
    public string SenhaHash { get; set; } = string.Empty;

    /// <summary>Melhorias cadastradas por este usuário.</summary>
    public ICollection<Melhoria> Melhorias { get; set; } = new List<Melhoria>();
}
