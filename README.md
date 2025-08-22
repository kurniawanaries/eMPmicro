# Bareskrim RI - Sistem Manajemen Kasus

Aplikasi Blazor Server (.NET 9) untuk sistem manajemen kasus kepolisian dengan alur kerja Officer → Investigator → Supervisor.

## Fitur Utama

### 1. Peran & Alur Kerja
- **Officer (Petugas)**: Membuat dan mengirimkan laporan
- **Investigator (Penyidik)**: Menerima laporan, menangani kasus, upload dokumen, detail kasus
- **Supervisor (Atasan)**: Meninjau dan menyetujui kasus

### 2. Alur Status Laporan
- Draft → Dikirim → Dalam Proses → Selesai → Ditutup

### 3. Alur Status Kasus
- Baru → Dalam Penyelidikan → Menunggu Persetujuan → Disetujui/Ditolak → Ditutup

### 4. Model Data
- **Laporan**: ID, Judul, Deskripsi, Status, DibuatOleh, TanggalDibuat
- **Kasus**: ID, NomorKasus, Status, Penyidik, TanggalDibuat, TanggalSelesai, CatatanPenyidik, LaporanId
- **Dokumen**: ID, NamaFile, JenisFile, UkuranFile, TanggalUpload, DiunggahOleh, Deskripsi, KasusId

## Teknologi

- .NET 9
- Blazor Server
- Entity Framework Core 9.0.0
- SQLite Database
- Bootstrap 5
- Razor Components

## Struktur Proyek

```
BareskrimApp/
├── Data/
│   ├── BareskrimDbContext.cs
│   └── DbInitializer.cs
├── Models/
│   ├── Laporan.cs
│   ├── Kasus.cs
│   ├── Dokumen.cs
│   └── StatusEnum.cs
├── Pages/
│   ├── App/
│   │   ├── AppShell/
│   │   │   ├── _Host.razor
│   │   │   ├── _Host.cshtml
│   │   │   └── Error.razor
│   │   ├── Officer/
│   │   │   ├── CreateReport.razor
│   │   │   └── ReportsList.razor
│   │   ├── Investigator/
│   │   │   ├── CasesList.razor
│   │   │   ├── CaseDetail.razor
│   │   │   └── UploadDocument.razor
│   │   └── Supervisor/
│   │       └── Approvals.razor
│   └── Index.razor
├── Services/
│   ├── Cases/
│   │   ├── CaseDetailService.cs
│   │   ├── ICaseDetailService.cs
│   │   ├── IKasusService.cs
│   │   └── KasusService.cs
│   ├── Documents/
│   │   ├── DokumenService.cs
│   │   └── IDokumenService.cs
│   ├── Navigation/
│   │   ├── INavigationService.cs
│   │   └── NavigationService.cs
│   ├── Reports/
│   │   ├── ILaporanService.cs
│   │   └── LaporanService.cs
│   ├── State/
│   │   ├── ComponentStateService.cs
│   │   └── IComponentStateService.cs
│   ├── Utilities/
│   │   ├── IUIUtilityService.cs
│   │   └── UIUtilityService.cs
│   └── Workflow/
│       ├── IWorkflowService.cs
│       └── WorkflowService.cs
├── Shared/
│   ├── Layout.razor
│   ├── MainLayout.razor
│   ├── NavMenu.razor
│   └── SimpleLayout.razor
└── wwwroot/
    ├── css/
    │   ├── blazor-ui.css
    │   ├── bootstrap/
    │   └── site.css
    └── favicon.ico
```

## Halaman Aplikasi

### Beranda (/)
- Dashboard dengan overview sistem
- Link ke semua fitur utama

### Officer
- **Buat Laporan** (/officer/create): Form pembuatan laporan baru
- **Daftar Laporan** (/officer/reports): Tabel semua laporan dengan filter dan aksi

### Investigator
- **Daftar Kasus** (/investigator/cases): Manajemen kasus dengan update status
- **Detail Kasus** (/investigator/case/{id}): Tampilan detail lengkap kasus dengan dokumen
- **Upload Dokumen** (/investigator/upload): Upload dokumen pendukung kasus

### Supervisor
- **Persetujuan Kasus** (/supervisor/approvals): Review dan approval kasus selesai

## Database

### Relasi
- Satu Laporan → Satu Kasus (One-to-One)
- Satu Kasus → Banyak Dokumen (One-to-Many)

### Fitur Database
- SQLite dengan Entity Framework Core 9.0.0
- Auto-creation database dengan `EnsureCreatedAsync()`
- Indexes pada Status dan NomorKasus untuk performa
- Cascade delete untuk integritas data

### Seed Data
Aplikasi secara otomatis mengisi database dengan:
- 20 Laporan contoh dari berbagai Officer dengan status random
- 20 Kasus yang terhubung dengan laporan (kecuali Draft)
- 15+ Dokumen pendukung kasus dengan berbagai jenis file
- Data mencakup semua status untuk demonstrasi alur kerja lengkap
- Tanggal random dalam 90 hari terakhir untuk realisme

## Cara Menjalankan

1. **Prerequisites**
   - .NET 9 SDK
   - Visual Studio 2022 atau VS Code

2. **Setup**
   ```bash
   cd eMPmicro
   dotnet restore
   dotnet run
   ```

3. **Akses**
   - Buka browser ke `https://localhost:5001` atau `http://localhost:5000`
   - Database SQLite akan dibuat otomatis di `Bareskrim.db`
   - Data sample akan di-seed otomatis saat pertama kali dijalankan

## Alur Kerja Demo

1. **Officer membuat laporan** → Status: Draft
2. **Officer mengirim laporan** → Status: Dikirim, Kasus otomatis dibuat dengan status "Baru"
3. **Investigator menugaskan kasus** → Status: Dalam Penyelidikan
4. **Investigator upload dokumen** → Dokumen ditambahkan ke kasus dengan metadata lengkap
5. **Investigator selesaikan kasus** → Status: Menunggu Persetujuan
6. **Supervisor review dan approve** → Status: Disetujui
7. **Supervisor tutup kasus** → Status: Ditutup

## Fitur Tambahan

- **Navigation Service**: Manajemen navigasi antar halaman dengan back button
- **Component State Service**: Manajemen state komponen untuk UX yang lebih baik
- **UI Utility Service**: Helper untuk formatting, badges, dan UI elements
- **Case Detail Service**: Service khusus untuk detail kasus dengan dokumen
- **Workflow Service**: Manajemen alur kerja status kasus dan laporan
- Filter dan pencarian di semua halaman
- Validasi form dengan Data Annotations
- Responsive design dengan Bootstrap 5
- Status badges berwarna untuk visualisasi
- Navigation menu yang intuitif
- Error handling dengan halaman error custom

## Arsitektur

- **Blazor Server**: Real-time UI updates tanpa page refresh
- **Service Layer**: Dependency injection untuk semua business logic
- **Repository Pattern**: Entity Framework Core sebagai data access layer
- **Component-based UI**: Razor components yang reusable
- **State Management**: Service-based state management untuk komponen

## Kontribusi

Sistem ini dirancang untuk demonstrasi dan dapat dikembangkan lebih lanjut dengan fitur seperti:
- Authentication dan Authorization (ASP.NET Core Identity)
- File upload yang sebenarnya dengan Azure Blob Storage
- Notifikasi real-time dengan SignalR
- Reporting dan analytics dengan Chart.js
- API endpoints dengan minimal APIs
- Unit testing dengan xUnit
- Logging dengan Serilog
- Health checks untuk monitoring

## Lisensi

Proyek ini dibuat untuk tujuan demonstrasi sistem manajemen kasus kepolisian.

## Catatan Teknis

- Menggunakan .NET 9 (preview) dengan fitur terbaru
- Entity Framework Core 9.0.0 dengan SQLite provider
- Blazor Server dengan Razor components
- Bootstrap 5 untuk UI framework
- Responsive design untuk mobile dan desktop
- Database auto-creation dan seeding
- Service-oriented architecture
