using System.ComponentModel.DataAnnotations;
using System.Reflection;

namespace PortalMelhorias.Helpers;

public static class EnumHelper
{
    /// <summary>Retorna o texto do [Display(Name=...)] de um valor de enum, ou o próprio nome.</summary>
    public static string GetDisplayName(this Enum value)
    {
        var member = value.GetType().GetMember(value.ToString()).FirstOrDefault();
        var attr = member?.GetCustomAttribute<DisplayAttribute>();
        return attr?.Name ?? value.ToString();
    }
}
