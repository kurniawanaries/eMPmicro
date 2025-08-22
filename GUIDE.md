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
```bash
# Install .NET 9.0 SDK
# Download dari: https://dotnet.microsoft.com/download/dotnet/9.0

# Install Visual Studio Code atau Visual Studio
# Install SQLite Browser untuk database management
```

### 2.2 Buat Project Baru
```bash
# Buat solution baru
dotnet new sln -n eMPmicro

# Buat Blazor Server project
dotnet new blazorserver -n BareskrimApp

# Tambahkan ke solution
dotnet sln add BareskrimApp/BareskrimApp.csproj

# Masuk ke project directory
cd BareskrimApp
```

### 2.3 Install NuGet Packages
```bash
# Entity Framework Core
dotnet add package Microsoft.EntityFrameworkCore.Sqlite
dotnet add package Microsoft.EntityFrameworkCore.Design
dotnet add package Microsoft.EntityFrameworkCore.Tools

# Blazor components
dotnet add package Microsoft.AspNetCore.Components.Web
```

---

## 🗄️ Struktur Database

### 3.1 Analisis Tabel
Berdasarkan sistem yang ada, kita perlu tabel:

**Kasus** - Informasi kasus kriminal
**Laporan** - Laporan dari officer
**Dokumen** - File pendukung kasus
**User** - Data pengguna dengan role

### 3.2 Design Database Schema
```sql
-- Tabel Kasus
CREATE TABLE Kasus (
    Id INTEGER PRIMARY KEY AUTOINCREMENT,
    NomorKasus TEXT NOT NULL,
    JudulKasus TEXT NOT NULL,
    Deskripsi TEXT,
    TanggalKejadian DATE,
    LokasiKejadian TEXT,
    Status TEXT,
    CreatedAt DATETIME DEFAULT CURRENT_TIMESTAMP
);

-- Tabel Laporan
CREATE TABLE Laporan (
    Id INTEGER PRIMARY KEY AUTOINCREMENT,
    KasusId INTEGER,
    OfficerId INTEGER,
    IsiLaporan TEXT,
    TanggalLaporan DATETIME DEFAULT CURRENT_TIMESTAMP,
    Status TEXT,
    FOREIGN KEY (KasusId) REFERENCES Kasus(Id)
);

-- Tabel Dokumen
CREATE TABLE Dokumen (
    Id INTEGER PRIMARY KEY AUTOINCREMENT,
    KasusId INTEGER,
    NamaFile TEXT NOT NULL,
    PathFile TEXT NOT NULL,
    TipeFile TEXT,
    UploadedAt DATETIME DEFAULT CURRENT_TIMESTAMP,
    FOREIGN KEY (KasusId) REFERENCES Kasus(Id)
);
```

---

## 🏗️ Model & Entity

### 4.1 Buat Model Classes
Buat folder `Models` dan file-file berikut:

**Models/Kasus.cs**
```csharp
public class Kasus
{
    public int Id { get; set; }
    public string NomorKasus { get; set; } = string.Empty;
    public string JudulKasus { get; set; } = string.Empty;
    public string? Deskripsi { get; set; }
    public DateTime? TanggalKejadian { get; set; }
    public string? LokasiKejadian { get; set; }
    public string Status { get; set; } = "Baru";
    public DateTime CreatedAt { get; set; } = DateTime.Now;
    
    // Navigation properties
    public virtual ICollection<Laporan> Laporans { get; set; } = new List<Laporan>();
    public virtual ICollection<Dokumen> Dokumens { get; set; } = new List<Dokumen>();
}
```

**Models/Laporan.cs**
```csharp
public class Laporan
{
    public int Id { get; set; }
    public int KasusId { get; set; }
    public int OfficerId { get; set; }
    public string IsiLaporan { get; set; } = string.Empty;
    public DateTime TanggalLaporan { get; set; } = DateTime.Now;
    public string Status { get; set; } = "Draft";
    
    // Navigation properties
    public virtual Kasus Kasus { get; set; } = null!;
}
```

**Models/Dokumen.cs**
```csharp
public class Dokumen
{
    public int Id { get; set; }
    public int KasusId { get; set; }
    public string NamaFile { get; set; } = string.Empty;
    public string PathFile { get; set; } = string.Empty;
    public string? TipeFile { get; set; }
    public DateTime UploadedAt { get; set; } = DateTime.Now;
    
    // Navigation properties
    public virtual Kasus Kasus { get; set; } = null!;
}
```

### 4.2 Buat Enum untuk Status
**Models/StatusEnum.cs**
```csharp
public enum StatusKasus
{
    Baru,
    DalamPenyelidikan,
    Selesai,
    Dibatalkan
}

public enum StatusLaporan
{
    Draft,
    Submitted,
    Approved,
    Rejected
}
```

---

## 🗃️ Database Context & Migration

### 5.1 Buat DbContext
Buat folder `Data` dan file:

**Data/BareskrimDbContext.cs**
```csharp
using Microsoft.EntityFrameworkCore;
using BareskrimApp.Models;

public class BareskrimDbContext : DbContext
{
    public BareskrimDbContext(DbContextOptions<BareskrimDbContext> options)
        : base(options)
    {
    }

    public DbSet<Kasus> Kasus { get; set; }
    public DbSet<Laporan> Laporan { get; set; }
    public DbSet<Dokumen> Dokumen { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        // Konfigurasi relasi dan constraints
        modelBuilder.Entity<Kasus>()
            .HasMany(k => k.Laporans)
            .WithOne(l => l.Kasus)
            .HasForeignKey(l => l.KasusId);

        modelBuilder.Entity<Kasus>()
            .HasMany(k => k.Dokumens)
            .WithOne(d => d.Kasus)
            .HasForeignKey(d => d.KasusId);
    }
}
```

### 5.2 Setup Database di Program.cs
```csharp
// Program.cs
using Microsoft.EntityFrameworkCore;
using BareskrimApp.Data;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddRazorPages();
builder.Services.AddServerSideBlazor();

// Tambahkan DbContext
builder.Services.AddDbContext<BareskrimDbContext>(options =>
    options.UseSqlite(builder.Configuration.GetConnectionString("DefaultConnection")));

// Tambahkan services
builder.Services.AddScoped<IKasusService, KasusService>();
builder.Services.AddScoped<ILaporanService, LaporanService>();
builder.Services.AddScoped<IDokumenService, DokumenService>();

var app = builder.Build();
```

### 5.3 Konfigurasi Connection String
**appsettings.json**
```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Data Source=Bareskrim.db"
  }
}
```

### 5.4 Buat Migration & Database
```bash
# Buat migration
dotnet ef migrations add InitialCreate

# Update database
dotnet ef database update
```

---

## 🔧 Services Layer

### 6.1 Buat Interface Services
Buat folder `Services` dengan subfolder:

**Services/Cases/IKasusService.cs**
```csharp
public interface IKasusService
{
    Task<List<Kasus>> GetAllKasusAsync();
    Task<Kasus?> GetKasusByIdAsync(int id);
    Task<Kasus> CreateKasusAsync(Kasus kasus);
    Task<Kasus> UpdateKasusAsync(Kasus kasus);
    Task DeleteKasusAsync(int id);
}
```

**Services/Reports/ILaporanService.cs**
```csharp
public interface ILaporanService
{
    Task<List<Laporan>> GetAllLaporanAsync();
    Task<Laporan?> GetLaporanByIdAsync(int id);
    Task<Laporan> CreateLaporanAsync(Laporan laporan);
    Task<Laporan> UpdateLaporanAsync(Laporan laporan);
    Task DeleteLaporanAsync(int id);
}
```

### 6.2 Implementasi Services
**Services/Cases/KasusService.cs**
```csharp
public class KasusService : IKasusService
{
    private readonly BareskrimDbContext _context;

    public KasusService(BareskrimDbContext context)
    {
        _context = context;
    }

    public async Task<List<Kasus>> GetAllKasusAsync()
    {
        return await _context.Kasus
            .Include(k => k.Laporans)
            .Include(k => k.Dokumens)
            .ToListAsync();
    }

    public async Task<Kasus?> GetKasusByIdAsync(int id)
    {
        return await _context.Kasus
            .Include(k => k.Laporans)
            .Include(k => k.Dokumens)
            .FirstOrDefaultAsync(k => k.Id == id);
    }

    public async Task<Kasus> CreateKasusAsync(Kasus kasus)
    {
        _context.Kasus.Add(kasus);
        await _context.SaveChangesAsync();
        return kasus;
    }

    public async Task<Kasus> UpdateKasusAsync(Kasus kasus)
    {
        _context.Entry(kasus).State = EntityState.Modified;
        await _context.SaveChangesAsync();
        return kasus;
    }

    public async Task DeleteKasusAsync(int id)
    {
        var kasus = await _context.Kasus.FindAsync(id);
        if (kasus != null)
        {
            _context.Kasus.Remove(kasus);
            await _context.SaveChangesAsync();
        }
    }
}
```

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
```razor
@page "/investigator/cases"
@using BareskrimApp.Services.Cases
@inject IKasusService KasusService
@inject NavigationManager Navigation

<h3>Daftar Kasus</h3>

@if (kasusList == null)
{
    <p>Loading...</p>
}
else
{
    <div class="row">
        @foreach (var kasus in kasusList)
        {
            <div class="col-md-4 mb-3">
                <div class="card">
                    <div class="card-body">
                        <h5 class="card-title">@kasus.JudulKasus</h5>
                        <p class="card-text">@kasus.NomorKasus</p>
                        <p class="card-text">Status: @kasus.Status</p>
                        <button class="btn btn-primary" @onclick="() => ViewCase(kasus.Id)">
                            Lihat Detail
                        </button>
                    </div>
                </div>
            </div>
        }
    </div>
}

@code {
    private List<Kasus>? kasusList;

    protected override async Task OnInitializedAsync()
    {
        kasusList = await KasusService.GetAllKasusAsync();
    }

    private void ViewCase(int id)
    {
        Navigation.NavigateTo($"/investigator/case/{id}");
    }
}
```

---

## 🧭 Navigation & Routing

### 8.1 Setup Navigation Menu
**Shared/NavMenu.razor**
```razor
<nav class="navbar navbar-expand-lg navbar-dark bg-dark">
    <div class="container">
        <a class="navbar-brand" href="">eMPmicro</a>
        
        <div class="navbar-nav">
            <a class="nav-link" href="/officer/reports">Laporan</a>
            <a class="nav-link" href="/investigator/cases">Kasus</a>
            <a class="nav-link" href="/supervisor/approvals">Persetujuan</a>
        </div>
    </div>
</nav>
```

### 8.2 Routing Configuration
**App.razor**
```razor
<Router AppAssembly="@typeof(App).Assembly">
    <Found Context="routeData">
        <RouteView RouteData="@routeData" DefaultLayout="@typeof(MainLayout)" />
    </Found>
    <NotFound>
        <PageTitle>Not found</PageTitle>
        <LayoutView Layout="@typeof(MainLayout)">
            <p>Halaman tidak ditemukan.</p>
        </LayoutView>
    </NotFound>
</Router>
```

---

## 🧪 Testing & Running

### 9.1 Build Project
```bash
# Build project
dotnet build

# Check for errors
dotnet build --verbosity normal
```

### 9.2 Run Application
```bash
# Run in development mode
dotnet run

# Atau dengan environment specific
dotnet run --environment Development
```

### 9.3 Test Fitur
1. **Buka browser** ke `https://localhost:5001`
2. **Test navigasi** antar halaman
3. **Test CRUD** untuk kasus dan laporan
4. **Test upload** dokumen
5. **Test workflow** approval

---

## 🔧 Troubleshooting

### 10.1 Common Issues

**Database Connection Error**
```bash
# Pastikan SQLite package terinstall
dotnet add package Microsoft.EntityFrameworkCore.Sqlite

# Check connection string di appsettings.json
# Pastikan path database benar
```

**Migration Error**
```bash
# Hapus folder Migrations jika ada masalah
rm -rf Migrations/

# Buat migration baru
dotnet ef migrations add InitialCreate
dotnet ef database update
```

**Build Error**
```bash
# Clean dan rebuild
dotnet clean
dotnet build

# Restore packages
dotnet restore
```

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
