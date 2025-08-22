using System.ComponentModel.DataAnnotations;

namespace BareskrimApp.Models;

public class Laporan
{
    public int Id { get; set; }
    
    [Required(ErrorMessage = "Judul laporan harus diisi")]
    [StringLength(200, ErrorMessage = "Judul tidak boleh lebih dari 200 karakter")]
    public string Judul { get; set; } = string.Empty;
    
    [Required(ErrorMessage = "Deskripsi laporan harus diisi")]
    public string Deskripsi { get; set; } = string.Empty;
    
    public StatusLaporan Status { get; set; } = StatusLaporan.Draft;
    
    [Required(ErrorMessage = "Nama pembuat laporan harus diisi")]
    public string DibuatOleh { get; set; } = string.Empty;
    
    public DateTime TanggalDibuat { get; set; } = DateTime.Now;
    
    // Navigation property
    public virtual Kasus? Kasus { get; set; }
}
