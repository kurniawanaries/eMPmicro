using System.ComponentModel.DataAnnotations;

namespace BareskrimApp.Models;

public class Dokumen
{
    public int Id { get; set; }
    
    [Required(ErrorMessage = "Nama file harus diisi")]
    public string NamaFile { get; set; } = string.Empty;
    
    [Required(ErrorMessage = "Jenis file harus diisi")]
    public string JenisFile { get; set; } = string.Empty;
    
    [Range(typeof(long), "1", "9223372036854775807", ErrorMessage = "Ukuran file (KB) harus lebih dari 0")]
    public long UkuranFile { get; set; }
    
    public DateTime TanggalUpload { get; set; } = DateTime.Now;
    
    [Required(ErrorMessage = "Nama pengunggah harus diisi")]
    public string DiunggahOleh { get; set; } = string.Empty;
    
    public string? Deskripsi { get; set; }
    
    // Foreign key
    public int KasusId { get; set; }
    
    // Navigation property
    public virtual Kasus Kasus { get; set; } = null!;
}
