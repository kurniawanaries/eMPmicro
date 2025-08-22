using BareskrimApp.Models;
using Microsoft.EntityFrameworkCore;

namespace BareskrimApp.Data;

public static class DbInitializer
{
    public static async Task InitializeAsync(BareskrimDbContext context)
    {
        // Ensure database is created
        await context.Database.EnsureCreatedAsync();

        // Check if data already exists
        if (await context.Laporan.AnyAsync())
        {
            return; // Database already seeded
        }

        // Sample Officers
        var officers = new[] { "AKP Budi Santoso", "IPDA Siti Nurhaliza", "AIPTU Ahmad Hidayat", "BRIPKA Maria Garcia", "BRIGPOL Joko Widodo" };

        // Sample Investigators
        var investigators = new[] { "KOMBES Bambang Trihatmodjo", "AKBP Sri Mulyani", "KOMBES Jusuf Kalla", "AKBP Megawati", "KOMBES Susilo Bambang" };

        // Sample Supervisors
        var supervisors = new[] { "IRJEN Tito Karnavian", "BRIGJEN Listyo Sigit", "IRJEN Gatot Nurmantyo" };

        // Sample report titles and descriptions
        var reportTemplates = new[]
        {
            ("Pencurian Kendaraan Bermotor", "Laporan pencurian motor Honda Vario 160cc warna hitam di area Mall Central Park"),
            ("Penipuan Online", "Korban tertipu penjual online yang tidak mengirimkan barang setelah pembayaran"),
            ("Penganiayaan", "Laporan penganiayaan di area terminal bus yang mengakibatkan luka-luka"),
            ("Kecelakaan Lalu Lintas", "Kecelakaan antara mobil dan motor di persimpangan Jalan Sudirman"),
            ("Pencurian dengan Pemberatan", "Pencurian dengan ancaman senjata tajam di minimarket"),
            ("Narkoba", "Penemuan paket mencurigakan yang diduga berisi narkoba"),
            ("Korupsi", "Laporan dugaan korupsi dalam pengadaan barang di instansi pemerintah"),
            ("Cyber Crime", "Penipuan melalui aplikasi investasi bodong"),
            ("Terorisme", "Laporan penemuan barang mencurigakan di area publik"),
            ("Pencucian Uang", "Transaksi mencurigakan yang diduga pencucian uang haram")
        };

        var random = new Random();
        var laporanList = new List<Laporan>();
        var kasusList = new List<Kasus>();
        var dokumenList = new List<Dokumen>();

        // Create 20 Laporan
        for (int i = 1; i <= 20; i++)
        {
            var template = reportTemplates[random.Next(reportTemplates.Length)];
            var status = (StatusLaporan)random.Next(5); // Random status
            
            var laporan = new Laporan
            {
                Judul = $"{template.Item1} #{i:D3}",
                Deskripsi = $"{template.Item2}. Laporan ini dibuat berdasarkan pengaduan masyarakat.",
                Status = status,
                DibuatOleh = officers[random.Next(officers.Length)],
                TanggalDibuat = DateTime.Now.AddDays(-random.Next(1, 91)) // Random date within 90 days
            };
            
            laporanList.Add(laporan);
        }

        // Save laporan first to get IDs
        context.Laporan.AddRange(laporanList);
        await context.SaveChangesAsync();

        // Create Kasus for non-draft laporan
        int runningCaseNumber = 1;
        for (int i = 1; i <= laporanList.Count; i++)
        {
            var laporan = laporanList[i - 1];
            if (laporan.Status == StatusLaporan.Draft)
            {
                continue; // No case yet for drafts
            }

            var kasusStatus = laporan.Status switch
            {
                StatusLaporan.Dikirim => StatusKasus.Baru,
                StatusLaporan.DalamProses => StatusKasus.DalamPenyelidikan,
                StatusLaporan.Selesai => StatusKasus.MenungguPersetujuan,
                StatusLaporan.Ditutup => StatusKasus.Disetujui,
                _ => StatusKasus.Baru
            };

            var penyidik = kasusStatus == StatusKasus.Baru
                ? "Menunggu Penugasan"
                : investigators[random.Next(investigators.Length)];

            var kasus = new Kasus
            {
                NomorKasus = $"KAS-{DateTime.Now.Year}-{runningCaseNumber:D4}",
                Status = kasusStatus,
                Penyidik = penyidik,
                TanggalDibuat = laporan.TanggalDibuat.AddDays(random.Next(1, 4)),
                TanggalSelesai = kasusStatus == StatusKasus.MenungguPersetujuan || kasusStatus == StatusKasus.Disetujui 
                    ? DateTime.Now.AddDays(-random.Next(1, 30)) 
                    : null,
                CatatanPenyidik = kasusStatus == StatusKasus.DalamPenyelidikan 
                    ? "Kasus sedang dalam tahap penyelidikan mendalam" 
                    : null,
                LaporanId = laporan.Id
            };

            runningCaseNumber++;
            kasusList.Add(kasus);
        }

        // Save kasus
        context.Kasus.AddRange(kasusList);
        await context.SaveChangesAsync();

        // Create 10+ Dokumen
        var documentTypes = new[] { "Foto", "PDF", "Video", "Dokumen", "Laporan Tambahan", "Bukti Digital" };
        var documentNames = new[]
        {
            "Foto_TKP", "Laporan_Penyelidikan", "Bukti_Fisik", "Surat_Pernyataan", "Rekaman_CCTV",
            "Hasil_Laboratorium", "Surat_Kuasa", "Berita_Acara", "Foto_Saksi", "Dokumen_Pendukung"
        };

        for (int i = 1; i <= 15; i++)
        {
            var kasus = kasusList[random.Next(kasusList.Count)];
            var docType = documentTypes[random.Next(documentTypes.Length)];
            var docName = documentNames[random.Next(documentNames.Length)];
            
            var dokumen = new Dokumen
            {
                NamaFile = $"{docName}_{i:D3}.{docType.ToLower()}",
                JenisFile = docType,
                UkuranFile = random.Next(100, 10000) * 1024, // Random size in bytes
                TanggalUpload = kasus.TanggalDibuat.AddDays(random.Next(1, 30)),
                DiunggahOleh = kasus.Penyidik,
                Deskripsi = $"Dokumen {docType} untuk kasus {kasus.NomorKasus}",
                KasusId = kasus.Id
            };
            
            dokumenList.Add(dokumen);
        }

        // Save dokumen
        context.Dokumen.AddRange(dokumenList);
        await context.SaveChangesAsync();

        // Update some laporan status based on kasus status
        foreach (var kasus in kasusList)
        {
            var laporan = laporanList.First(l => l.Id == kasus.LaporanId);
            switch (kasus.Status)
            {
                case StatusKasus.DalamPenyelidikan:
                    laporan.Status = StatusLaporan.DalamProses;
                    break;
                case StatusKasus.MenungguPersetujuan:
                    laporan.Status = StatusLaporan.Selesai;
                    break;
                case StatusKasus.Disetujui:
                    laporan.Status = StatusLaporan.Ditutup;
                    break;
            }
        }

        await context.SaveChangesAsync();
    }
}
