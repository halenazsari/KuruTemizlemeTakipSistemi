namespace KuruTemizleme.Business.YapayZeka;

public enum MesajRolu
{
    Sistem,
    Kullanici,
    Asistan
}

/// <summary>Yapay zekâ ile yapılan konuşmadaki tek bir mesaj.</summary>
public record SohbetMesaji(MesajRolu Rol, string Icerik)
{
    public DateTime Zaman { get; init; } = DateTime.Now;

    public static SohbetMesaji Sistem(string icerik) => new(MesajRolu.Sistem, icerik);
    public static SohbetMesaji Kullanici(string icerik) => new(MesajRolu.Kullanici, icerik);
    public static SohbetMesaji Asistan(string icerik) => new(MesajRolu.Asistan, icerik);
}
