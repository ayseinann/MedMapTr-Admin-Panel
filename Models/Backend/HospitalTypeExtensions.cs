using System.ComponentModel.DataAnnotations;
using System.Reflection;

namespace medmaptr_admin.Models.Backend;

public static class HospitalTypeExtensions
{
    public static string GetDisplayName(this HospitalType type)
    {
        var member = type.GetType().GetMember(type.ToString());
        if (member.Length == 0)
        {
            return type.ToString();
        }

        var display = member[0].GetCustomAttribute<DisplayAttribute>();
        return display?.GetName() ?? type.ToString();
    }
}
