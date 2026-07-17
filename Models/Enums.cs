using System.ComponentModel.DataAnnotations;

namespace PortalMelhorias.Models;

/// <summary>
/// Situação da melhoria dentro do fluxo de aprovação.
/// </summary>
public enum StatusMelhoria
{
    [Display(Name = "Rascunho")]
    Rascunho = 0,

    [Display(Name = "Em Análise")]
    EmAnalise = 1,

    [Display(Name = "Aprovada")]
    Aprovada = 2,

    [Display(Name = "Rejeitada")]
    Rejeitada = 3,

    [Display(Name = "Concluída")]
    Concluida = 4
}

/// <summary>
/// Área/categoria à qual a ideia de melhoria se aplica.
/// </summary>
public enum CategoriaMelhoria
{
    [Display(Name = "Processos")]
    Processos = 0,

    [Display(Name = "Tecnologia")]
    Tecnologia = 1,

    [Display(Name = "Atendimento")]
    Atendimento = 2,

    [Display(Name = "Segurança")]
    Seguranca = 3,

    [Display(Name = "Ambiente / Sustentabilidade")]
    Ambiente = 4,

    [Display(Name = "Outros")]
    Outros = 5
}

/// <summary>
/// Prioridade sugerida para implementação da melhoria.
/// </summary>
public enum PrioridadeMelhoria
{
    [Display(Name = "Baixa")]
    Baixa = 0,

    [Display(Name = "Média")]
    Media = 1,

    [Display(Name = "Alta")]
    Alta = 2
}
