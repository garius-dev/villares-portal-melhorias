using System.ComponentModel;
using System.ComponentModel.DataAnnotations;

namespace PortalMelhorias.Models;

/// <summary>
/// Ideia de melhoria submetida ao portal, com seu fluxo de aprovação.
/// </summary>
public class Melhoria
{
    public int Id { get; set; }

    [Required(ErrorMessage = "Informe um título.")]
    [StringLength(120, MinimumLength = 5, ErrorMessage = "O título deve ter entre 5 e 120 caracteres.")]
    [Display(Name = "Título")]
    public string Titulo { get; set; } = string.Empty;

    [Required(ErrorMessage = "Descreva a melhoria.")]
    [StringLength(2000, MinimumLength = 10, ErrorMessage = "A descrição deve ter no mínimo 10 caracteres.")]
    [DataType(DataType.MultilineText)]
    [Display(Name = "Descrição")]
    public string Descricao { get; set; } = string.Empty;

    [Display(Name = "Categoria")]
    public CategoriaMelhoria Categoria { get; set; } = CategoriaMelhoria.Processos;

    [Display(Name = "Prioridade")]
    public PrioridadeMelhoria Prioridade { get; set; } = PrioridadeMelhoria.Media;

    [Display(Name = "Status")]
    public StatusMelhoria Status { get; set; } = StatusMelhoria.Rascunho;

    [Display(Name = "Benefício esperado")]
    [StringLength(500)]
    [DataType(DataType.MultilineText)]
    public string? BeneficioEsperado { get; set; }

    [Display(Name = "Setor responsável")]
    [StringLength(100)]
    public string? SetorResponsavel { get; set; }

    [Display(Name = "Data de criação")]
    [DisplayFormat(DataFormatString = "{0:dd/MM/yyyy HH:mm}")]
    public DateTime DataCriacao { get; set; } = DateTime.Now;

    [Display(Name = "Última atualização")]
    [DisplayFormat(DataFormatString = "{0:dd/MM/yyyy HH:mm}")]
    public DateTime? DataAtualizacao { get; set; }

    // Relacionamento com o autor
    [Display(Name = "Autor")]
    public int? UsuarioId { get; set; }
    public Usuario? Usuario { get; set; }
}
