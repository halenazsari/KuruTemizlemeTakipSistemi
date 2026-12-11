using System.ComponentModel.DataAnnotations;
using System.Reflection;

namespace KuruTemizleme.Entities;

/// <summary>Enum değerlerinin Türkçe görünen adlarını [Display] özniteliğinden okur.</summary>
public static class EnumExtensions
{
    public static string GorunenAd(this Enum value)
    {
        FieldInfo? field = value.GetType().GetField(value.ToString());
        return field?.GetCustomAttribute<DisplayAttribute>()?.Name ?? value.ToString();
    }

    /// <summary>Enum'un tüm değerlerini (değer, görünen ad) listesi olarak döndürür; ComboBox doldurmak için.</summary>
    public static List<KeyValuePair<T, string>> TumDegerler<T>() where T : struct, Enum =>
        Enum.GetValues<T>().Select(v => new KeyValuePair<T, string>(v, v.GorunenAd())).ToList();
}
