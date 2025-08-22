# Panduan Lengkap Pengembangan Sistem eMPmicro
## Untuk Developer Entry Level & Fresh Graduate

### 📋 Daftar Isi
1. [Persiapan Awal](#persiapan-awal)
2. [Setup Development Environment](#setup-development-environment)
3. [Struktur Database](#struktur-database)
4. [Model & Entity](#model--entity)
5. [Database Context & Migration](#database-context--migration)
6. [Services Layer](#services-layer)
7. [Blazor Components](#blazor-components)
8. [Navigation & Routing](#navigation--routing)
9. [Testing & Running](#testing--running)
10. [Troubleshooting](#troubleshooting)

---

## 🚀 Persiapan Awal

### 1.1 Analisis Kebutuhan Sistem
Sistem eMPmicro adalah aplikasi manajemen kasus kriminal dengan fitur:
- **Role-based access**: Officer, Investigator, Supervisor
- **Manajemen Kasus**: CRUD operasi untuk kasus kriminal
- **Manajemen Laporan**: Pembuatan dan tracking laporan
- **Upload Dokumen**: Penyimpanan dokumen pendukung
- **Workflow Approval**: Sistem persetujuan berjenjang

### 1.2 Teknologi yang Digunakan
- **.NET 9.0** - Framework utama
- **Blazor Server** - UI framework
- **Entity Framework Core** - ORM untuk database
- **SQLite** - Database lokal
- **Bootstrap** - CSS framework

---

## 🛠️ Setup Development Environment

### 2.1 Install Tools
- Install .NET 9.0 SDK dari website resmi Microsoft
- Install Visual Studio Code atau Visual Studio
- Install SQLite Browser untuk database management

### 2.2 Buat Project Baru
- Buat solution baru dengan nama eMPmicro
- Buat Blazor Server project dengan nama BareskrimApp
- Tambahkan project ke solution
- Masuk ke project directory

### 2.3 Install NuGet Packages
- Entity Framework Core packages untuk SQLite
- Blazor components packages
- Design dan Tools packages untuk EF Core

---

## 🗄️ Struktur Database

### 3.1 Analisis Tabel
Berdasarkan sistem yang ada, kita perlu tabel:

**Kasus** - Informasi kasus kriminal
**Laporan** - Laporan dari officer
**Dokumen** - File pendukung kasus
**User** - Data pengguna dengan role

### 3.2 Design Database Schema
Database terdiri dari 3 tabel utama:
- **Tabel Kasus**: Menyimpan informasi kasus kriminal dengan field seperti nomor kasus, judul, deskripsi, tanggal kejadian, lokasi, dan status
- **Tabel Laporan**: Menyimpan laporan dari officer dengan relasi ke kasus
- **Tabel Dokumen**: Menyimpan file pendukung kasus dengan informasi nama file, path, dan tipe file

---

## 🏗️ Model & Entity

### 4.1 Buat Model Classes
Buat folder `Models` dan file-file berikut:

**Models/Kasus.cs**
- Class dengan properties untuk Id, NomorKasus, JudulKasus, Deskripsi, TanggalKejadian, LokasiKejadian, Status, dan CreatedAt
- Navigation properties untuk Laporans dan Dokumens

**Models/Laporan.cs**
- Class dengan properties untuk Id, KasusId, OfficerId, IsiLaporan, TanggalLaporan, dan Status
- Navigation property untuk Kasus

**Models/Dokumen.cs**
- Class dengan properties untuk Id, KasusId, NamaFile, PathFile, TipeFile, dan UploadedAt
- Navigation property untuk Kasus

### 4.2 Buat Enum untuk Status
**Models/StatusEnum.cs**
- Enum StatusKasus dengan nilai Baru, DalamPenyelidikan, Selesai, Dibatalkan
- Enum StatusLaporan dengan nilai Draft, Submitted, Approved, Rejected

---

## 🗃️ Database Context & Migration

### 5.1 Buat DbContext
Buat folder `Data` dan file:

**Data/BareskrimDbContext.cs**
- Class yang inherit dari DbContext
- DbSet properties untuk Kasus, Laporan, dan Dokumen
- Konfigurasi relasi antar entity di OnModelCreating method

### 5.2 Setup Database di Program.cs
- Tambahkan DbContext ke service container
- Konfigurasi connection string
- Tambahkan services untuk Kasus, Laporan, dan Dokumen

### 5.3 Konfigurasi Connection String
**appsettings.json**
- Tambahkan connection string untuk SQLite database

### 5.4 Buat Migration & Database
- Buat migration awal dengan Entity Framework CLI
- Update database dengan migration yang dibuat

---

## 🔧 Services Layer

### 6.1 Buat Interface Services
Buat folder `Services` dengan subfolder:

**Services/Cases/IKasusService.cs**
- Interface dengan method untuk CRUD operasi kasus
- Method async untuk GetAllKasusAsync, GetKasusByIdAsync, CreateKasusAsync, UpdateKasusAsync, dan DeleteKasusAsync

**Services/Reports/ILaporanService.cs**
- Interface dengan method untuk CRUD operasi laporan
- Method async untuk operasi laporan

### 6.2 Implementasi Services
**Services/Cases/KasusService.cs**
- Implementasi IKasusService dengan dependency injection DbContext
- Method untuk mengambil semua kasus dengan Include untuk relasi
- Method untuk operasi CRUD dengan async/await pattern

---

## 🎨 Blazor Components

### 7.1 Struktur Pages
Buat folder `Pages` dengan struktur:

```
Pages/
├── Index.razor (Homepage)
├── App/
│   ├── Officer/
│   │   ├── CreateReport.razor
│   │   ├── ReportsList.razor
│   │   └── ReportDetail.razor
│   ├── Investigator/
│   │   ├── CasesList.razor
│   │   ├── CaseDetail.razor
│   │   └── UploadDocument.razor
│   └── Supervisor/
│       └── Approvals.razor
```

### 7.2 Contoh Component: CasesList.razor
- Component untuk menampilkan daftar kasus
- Menggunakan dependency injection untuk KasusService
- Menampilkan loading state dan list kasus dalam card layout
- Navigation ke detail kasus saat tombol diklik

---

## 🧭 Navigation & Routing

### 8.1 Setup Navigation Menu
**Shared/NavMenu.razor**
- Navbar dengan brand eMPmicro
- Navigation links untuk Officer, Investigator, dan Supervisor

### 8.2 Routing Configuration
**App.razor**
- Router component dengan AppAssembly
- RouteView untuk halaman yang ditemukan
- LayoutView untuk halaman not found

---

## 🧪 Testing & Running

### 9.1 Build Project
- Build project dengan dotnet build
- Check untuk error dengan verbosity normal

### 9.2 Run Application
- Run dalam development mode
- Atau dengan environment specific

### 9.3 Test Fitur
1. **Buka browser** ke localhost
2. **Test navigasi** antar halaman
3. **Test CRUD** untuk kasus dan laporan
4. **Test upload** dokumen
5. **Test workflow** approval

---

## 🔧 Troubleshooting

### 10.1 Common Issues

**Database Connection Error**
- Pastikan SQLite package terinstall
- Check connection string di appsettings.json
- Pastikan path database benar

**Migration Error**
- Hapus folder Migrations jika ada masalah
- Buat migration baru
- Update database

**Build Error**
- Clean dan rebuild project
- Restore packages

### 10.2 Debug Tips
1. **Gunakan Developer Tools** browser untuk debug JavaScript
2. **Check Console** untuk error messages
3. **Gunakan breakpoints** di Visual Studio/Code
4. **Check Database** dengan SQLite Browser

---

## 📚 Referensi & Learning Path

### 11.1 Dokumentasi Resmi
- [Blazor Documentation](https://docs.microsoft.com/en-us/aspnet/core/blazor/)
- [Entity Framework Core](https://docs.microsoft.com/en-us/ef/core/)
- [.NET 9 Documentation](https://docs.microsoft.com/en-us/dotnet/)

### 11.2 Next Steps
1. **Implementasi Authentication** dengan Identity
2. **Tambah Logging** dengan Serilog
3. **Implementasi Caching** dengan Redis
4. **Tambah Unit Testing** dengan xUnit
5. **Deploy ke Production** dengan Docker

---

## 🎯 Checklist Development

- [ ] Setup project structure
- [ ] Install required packages
- [ ] Create database models
- [ ] Setup DbContext
- [ ] Create migrations
- [ ] Implement services
- [ ] Create Blazor components
- [ ] Setup navigation
- [ ] Test CRUD operations
- [ ] Test file upload
- [ ] Test workflow
- [ ] Deploy and test

---

**Selamat! Anda telah berhasil membuat sistem eMPmicro dari awal! 🎉**

*Panduan ini dibuat untuk membantu developer entry level memahami proses pengembangan aplikasi Blazor Server dengan Entity Framework Core secara step-by-step.*
