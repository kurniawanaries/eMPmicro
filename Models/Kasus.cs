using System.ComponentModel.DataAnnotations;

namespace BareskrimApp.Models;

public class Kasus
{
    public int Id { get; set; }
    
    [Required(ErrorMessage = "Nomor kasus harus diisi")]
    [StringLength(50, ErrorMessage = "Nomor kasus tidak boleh lebih dari 50 karakter")]
    public string NomorKasus { get; set; } = string.Empty;
    
    public StatusKasus Status { get; set; } = StatusKasus.Baru;
    
    [Required(ErrorMessage = "Nama penyidik harus diisi")]
    public string Penyidik { get; set; } = string.Empty;
    
    public DateTime TanggalDibuat { get; set; } = DateTime.Now;
    
    public DateTime? TanggalSelesai { get; set; }
    
    public string? CatatanPenyidik { get; set; }
    
    // Foreign key
    public int LaporanId { get; set; }
    
    // Navigation properties
    public virtual Laporan Laporan { get; set; } = null!;
    public virtual ICollection<Dokumen> Dokumen { get; set; } = new List<Dokumen>();
}
