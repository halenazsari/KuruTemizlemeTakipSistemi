using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;

namespace KuruTemizleme.DataAccess;

/// <summary>Veritabanına yazma sırasında oluşan hataları kullanıcıya anlaşılır biçimde taşır.</summary>
public class VeriErisimException : Exception
{
    public VeriErisimException(string message, Exception? inner = null) : base(message, inner)
    {
    }

    /// <summary>SQLite hata kodlarını Türkçe açıklamaya çevirir.</summary>
    public static string Acikla(DbUpdateException ex)
    {
        if (ex.InnerException is SqliteException sqlite)
        {
            // 19 = SQLITE_CONSTRAINT (benzersizlik veya yabancı anahtar ihlali)
            if (sqlite.SqliteErrorCode == 19)
            {
                if (sqlite.Message.Contains("UNIQUE", StringComparison.OrdinalIgnoreCase))
                    return "Bu bilgilerle kayıtlı başka bir kayıt zaten var (benzersiz alan tekrar ediyor).";
                if (sqlite.Message.Contains("FOREIGN KEY", StringComparison.OrdinalIgnoreCase))
                    return "Bu kayıt başka kayıtlarla ilişkili olduğu için işlem yapılamıyor.";
            }
            if (sqlite.SqliteErrorCode is 5 or 6) // BUSY / LOCKED
                return "Veritabanı şu anda meşgul. Lütfen tekrar deneyin.";
        }
        return "Veritabanına kaydedilirken bir hata oluştu: " + (ex.InnerException?.Message ?? ex.Message);
    }
}
