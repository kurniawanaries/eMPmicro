# PANDUAN LENGKAP: Membuat Sistem CRUD Blazor dari Nol
## Untuk Pemula Tanpa Pengalaman Programming

### Persiapan Awal

**TUJUAN:** Persiapan awal diperlukan untuk memastikan semua alat dan software yang dibutuhkan tersedia di komputer Anda sebelum mulai membuat aplikasi.

**TEORI DASAR:** Sebelum memulai pengembangan aplikasi, komputer harus dalam kondisi siap dengan sistem operasi yang berfungsi normal dan koneksi internet yang stabil. Persiapan ini memastikan semua proses download dan instalasi berjalan lancar tanpa gangguan.

**PENJELASAN UNTUK PEMULA:** Bayangkan Anda akan memasak. Sebelum mulai memasak, Anda perlu memastikan kompor menyala, air mengalir, dan semua bahan tersedia. Sama seperti itu, sebelum membuat aplikasi, komputer Anda harus siap dengan sistem yang berjalan normal dan internet yang stabil. Ini seperti mempersiapkan "dapur digital" Anda sebelum mulai "memasak" aplikasi.

**Langkah 1: Menyalakan Laptop**
- Nyalakan laptop Anda
- Pastikan terhubung ke internet
- Tunggu hingga sistem operasi selesai loading

====================================================================================================

**TUJUAN:** .NET SDK adalah framework yang diperlukan untuk menjalankan dan mengembangkan aplikasi Blazor. Tanpa ini, aplikasi tidak akan bisa dibuat atau dijalankan.

**TEORI DASAR:** .NET SDK (Software Development Kit) adalah platform pengembangan yang dikembangkan oleh Microsoft yang menyediakan runtime environment, compiler, dan tools untuk membuat aplikasi. Blazor adalah framework web yang berjalan di atas .NET, sehingga memerlukan .NET SDK untuk kompilasi dan eksekusi kode C# menjadi aplikasi web yang dapat dijalankan di browser.

**PENJELASAN UNTUK PEMULA:** .NET SDK seperti "mesin" yang akan mengubah kode yang Anda tulis menjadi aplikasi yang bisa dijalankan. Bayangkan Anda menulis resep dalam bahasa C# (seperti bahasa Indonesia), .NET SDK adalah "dapur lengkap" yang akan mengubah resep itu menjadi makanan yang bisa dimakan. Tanpa .NET SDK, kode Anda hanya akan menjadi teks biasa yang tidak bisa dijalankan komputer.

**Langkah 2: Download dan Install .NET SDK**
- Buka browser dan kunjungi: https://dotnet.microsoft.com/download
- Klik "Download .NET SDK" (pilih versi terbaru)
- Jalankan file installer yang didownload
- Ikuti instruksi instalasi (klik Next, Next, Install)
- Restart laptop jika diminta

====================================================================================================

**TUJUAN:** Visual Studio Code adalah editor kode yang gratis dan powerful untuk menulis kode. Ini akan menjadi tempat Anda menulis semua kode aplikasi.

**TEORI DASAR:** Visual Studio Code adalah Integrated Development Environment (IDE) ringan yang dikembangkan oleh Microsoft. IDE ini menyediakan fitur-fitur seperti syntax highlighting, IntelliSense (autocomplete), debugging, dan extension marketplace. Untuk pengembangan Blazor, VS Code lebih ringan dibanding Visual Studio full version namun tetap powerful dengan extension C# yang dapat diinstall.

**PENJELASAN UNTUK PEMULA:** Visual Studio Code adalah "toko alat tulis digital" tempat Anda akan menulis kode. Bayangkan Anda akan menulis surat - Anda butuh kertas, pena, dan mungkin penggaris. VS Code memberikan Anda "kertas digital" dengan fitur khusus seperti spell checker otomatis, highlight kata-kata penting, dan saran kata-kata. Ini seperti Microsoft Word, tapi khusus untuk menulis kode program, bukan surat biasa.

**Langkah 3: Download dan Install Visual Studio Code**
- Buka browser dan kunjungi: https://code.visualstudio.com/
- Klik tombol download untuk macOS
- Jalankan file installer yang didownload
- Drag Visual Studio Code ke folder Applications
- Buka Visual Studio Code dari Applications

====================================================================================================

**TUJUAN:** Extension C# diperlukan agar Visual Studio Code bisa mengenali dan membantu Anda menulis kode C# dengan fitur seperti syntax highlighting, autocomplete, dan debugging.

**TEORI DASAR:** Extension adalah komponen tambahan yang dapat diinstall di VS Code untuk menambahkan fitur khusus untuk bahasa pemrograman tertentu. Extension C# dari Microsoft menyediakan Language Server Protocol (LSP) yang memberikan fitur seperti syntax highlighting, code completion, error detection, dan debugging untuk bahasa C#. Tanpa extension ini, VS Code tidak akan mengenali kode C# dan tidak akan memberikan fitur-fitur bantuan coding yang diperlukan.

**PENJELASAN UNTUK PEMULA:** Extension seperti "add-on" atau "tambahan" yang membuat VS Code lebih pintar. Bayangkan VS Code adalah smartphone kosong - extension C# adalah "aplikasi" yang membuat smartphone itu bisa membaca dan memahami bahasa C#. Tanpa extension ini, VS Code akan seperti smartphone tanpa aplikasi - bisa digunakan untuk hal dasar, tapi tidak bisa melakukan hal-hal khusus seperti membaca kode C# atau memberikan saran otomatis.

**Langkah 4: Install Extension C# di Visual Studio Code**
- Di Visual Studio Code, klik icon Extensions (atau tekan Ctrl+Shift+X)
- Ketik "C#" di search box
- Install extension "C#" dari Microsoft
- Install extension "C# Dev Kit" dari Microsoft
- Restart Visual Studio Code

### Membuat Project Baru

**TUJUAN:** Membuat folder project untuk menyimpan semua file aplikasi Anda di satu tempat yang terorganisir.

**TEORI DASAR:** Project folder adalah struktur direktori yang mengorganisir semua file yang berkaitan dengan satu aplikasi. Dalam pengembangan software, organisasi file yang baik sangat penting untuk maintainability dan collaboration. Terminal adalah command-line interface yang memungkinkan Anda berinteraksi dengan sistem operasi melalui perintah teks, yang lebih efisien untuk operasi file dan direktori dibanding GUI.

**PENJELASAN UNTUK PEMULA:** Project folder seperti "lemari arsip" untuk aplikasi Anda. Bayangkan Anda akan membuat album foto - Anda butuh folder khusus untuk menyimpan semua foto, kertas, dan dekorasi dalam satu tempat. Terminal seperti "remote control" untuk komputer - alih-alih klik mouse, Anda ketik perintah seperti "buat folder baru" atau "pindah ke folder tertentu". Ini seperti berbicara langsung dengan komputer dalam bahasa yang dipahaminya.

**Langkah 5: Buat Folder Project**
- Buka Terminal (Cmd+Space, ketik "Terminal")
- Ketik: `cd Desktop`
- Ketik: `mkdir BlazorProject`
- Ketik: `cd BlazorProject`

====================================================================================================

**TUJUAN:** Template Blazor Server akan membuat struktur project lengkap dengan semua file yang diperlukan untuk aplikasi web Blazor, sehingga Anda tidak perlu membuat dari awal.

**TEORI DASAR:** Template adalah kerangka project yang sudah disiapkan dengan struktur file, konfigurasi, dan dependencies yang diperlukan untuk jenis aplikasi tertentu. Blazor Server adalah salah satu hosting model Blazor dimana aplikasi berjalan di server dan berkomunikasi dengan browser melalui SignalR connection. Command `dotnet new` adalah .NET CLI tool yang memungkinkan pembuatan project baru berdasarkan template yang tersedia, menghemat waktu setup project.

**PENJELASAN UNTUK PEMULA:** Template seperti "cetak biru" atau "pola" yang sudah jadi. Bayangkan Anda akan membangun rumah - alih-alih mulai dari nol, Anda bisa menggunakan "cetak biru" yang sudah lengkap dengan denah kamar, ukuran pintu, dan posisi jendela. Command `dotnet new` seperti "mesin ajaib" yang akan mengubah cetak biru itu menjadi rumah lengkap dalam hitungan detik. Anda tidak perlu menggambar denah sendiri atau menghitung ukuran - semuanya sudah disiapkan!

**Langkah 6: Buat Project Blazor**
- Di terminal, ketik: `dotnet new blazorserver -n CrudDemo`
- Ketik: `cd CrudDemo`
- Tunggu hingga proses selesai

====================================================================================================

**TUJUAN:** Membuka project di Visual Studio Code memungkinkan Anda melihat dan mengedit semua file project dengan interface yang user-friendly.

**TEORI DASAR:** Visual Studio Code menggunakan workspace concept dimana satu folder project dapat dibuka sebagai workspace. Workspace ini akan menampilkan file explorer, integrated terminal, dan berbagai panel yang memudahkan navigasi dan editing file. Interface VS Code dirancang dengan prinsip "everything is a file" sehingga semua komponen project dapat diakses dan dimodifikasi melalui file system yang terorganisir.

**PENJELASAN UNTUK PEMULA:** Workspace seperti "ruang kerja" atau "meja kerja" di VS Code. Bayangkan Anda membuka lemari arsip tadi - sekarang Anda butuh meja kerja untuk melihat dan mengedit semua dokumen. VS Code akan menampilkan "lemari arsip" (file explorer) di sebelah kiri, "meja kerja" (editor) di tengah, dan "alat-alat" (terminal, extensions) di berbagai tempat. Sekarang Anda bisa melihat semua file project dan mulai bekerja dengan nyaman!

**Langkah 7: Buka Project di Visual Studio Code**
- Di Visual Studio Code, klik File → Open Folder
- Pilih folder CrudDemo yang baru dibuat
- Klik "Select Folder"

### Membuat Database dan Model

**TUJUAN:** Package Entity Framework diperlukan untuk menghubungkan aplikasi dengan database SQLite, memungkinkan aplikasi menyimpan dan mengambil data produk.

**TEORI DASAR:** Entity Framework Core adalah Object-Relational Mapping (ORM) framework yang memungkinkan developer bekerja dengan database menggunakan object-oriented approach. Package manager NuGet adalah sistem manajemen package untuk .NET yang memungkinkan instalasi library dan dependencies. SQLite adalah database serverless yang menyimpan data dalam file tunggal, ideal untuk aplikasi development dan production yang tidak memerlukan database server terpisah.

**PENJELASAN UNTUK PEMULA:** Package seperti "bahan-bahan" yang dibutuhkan untuk membuat aplikasi. Bayangkan Anda akan membuat kue - Anda butuh tepung, telur, gula, dan mentega. Package database adalah "bahan-bahan" yang membuat aplikasi bisa menyimpan dan mengambil data. Entity Framework seperti "resep" yang mengajarkan aplikasi cara berbicara dengan database. SQLite seperti "lemari es kecil" yang menyimpan data dalam file komputer, tidak perlu server terpisah seperti database besar.

**Langkah 8: Install Package Database**
- Di terminal (dalam folder CrudDemo), ketik:
  ```
  dotnet add package Microsoft.EntityFrameworkCore.Sqlite
  dotnet add package Microsoft.EntityFrameworkCore.Design
  dotnet add package Microsoft.EntityFrameworkCore.Tools
  ```

====================================================================================================

**TUJUAN:** Folder Data akan menyimpan semua file yang berhubungan dengan database dan data access, menjaga organisasi project yang rapi.

**TEORI DASAR:** Separation of Concerns adalah prinsip arsitektur software yang memisahkan tanggung jawab berbeda ke dalam komponen terpisah. Folder Data mengikuti prinsip ini dengan mengelompokkan semua komponen yang berhubungan dengan data persistence. Struktur folder yang terorganisir memudahkan maintenance, testing, dan collaboration dalam pengembangan software. Naming convention yang konsisten juga membantu developer lain memahami struktur project dengan cepat.

**PENJELASAN UNTUK PEMULA:** Separation of Concerns seperti "mengelompokkan barang berdasarkan jenisnya". Bayangkan dapur Anda - Anda punya rak untuk piring, rak untuk gelas, dan rak untuk sendok. Tidak mungkin Anda campur piring dengan sendok dalam satu rak! Folder Data adalah "rak khusus" untuk semua hal yang berhubungan dengan data (seperti database, file penyimpanan). Ini membuat project Anda rapi dan mudah dicari, seperti dapur yang terorganisir dengan baik.

**Langkah 9: Buat Folder Data**
- Di Visual Studio Code, klik kanan pada folder CrudDemo
- Pilih "New Folder"
- Beri nama "Data"

====================================================================================================

**TUJUAN:** AppDbContext adalah kelas yang menghubungkan model data dengan database. Ini seperti jembatan antara kode aplikasi dan database SQLite.

**TEORI DASAR:** DbContext adalah kelas utama dalam Entity Framework Core yang mewakili session dengan database. Kelas ini mengelola connection, tracking changes, dan menyediakan API untuk query dan persist data. DbSet<T> adalah property yang merepresentasikan tabel dalam database, dimana T adalah entity type. Inheritance dari DbContext memungkinkan customisasi behavior seperti connection string, model configuration, dan database initialization.

**PENJELASAN UNTUK PEMULA:** AppDbContext seperti "penerjemah" atau "juru bahasa" antara aplikasi Anda dan database. Bayangkan Anda berbicara bahasa Indonesia, tapi database hanya mengerti bahasa SQL. AppDbContext adalah orang yang menerjemahkan apa yang Anda katakan ke bahasa yang dipahami database. DbSet seperti "daftar" atau "katalog" yang memberitahu database tabel apa yang harus dibuat. Ini seperti membuat "peta" yang menunjukkan struktur database yang Anda inginkan.

**Langkah 10: Buat File AppDbContext.cs**
- Klik kanan pada folder Data
- Pilih "New File"
- Beri nama "AppDbContext.cs"
- Copy paste kode berikut:

```csharp
using Microsoft.EntityFrameworkCore;
using CrudDemo.Models;

namespace CrudDemo.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
        {
        }

        public DbSet<Product> Products { get; set; }
    }
}
```

====================================================================================================

**TUJUAN:** Folder Models akan menyimpan kelas-kelas yang merepresentasikan struktur data dalam aplikasi, seperti data produk yang akan disimpan di database.

**TEORI DASAR:** Model adalah representasi dari data dan business logic dalam aplikasi. Dalam konteks Entity Framework, model adalah Plain Old CLR Objects (POCO) yang merepresentasikan tabel database. Model mengikuti prinsip Domain-Driven Design dimana business entities didefinisikan dengan jelas. Properties dalam model akan menjadi kolom dalam database, dan Entity Framework akan secara otomatis melakukan mapping antara object properties dan database columns.

**PENJELASAN UNTUK PEMULA:** Model seperti "cetakan" atau "template" untuk data yang akan disimpan. Bayangkan Anda akan membuat kartu nama - Anda butuh template yang menunjukkan di mana nama, di mana alamat, dan di mana nomor telepon. Model Product adalah "cetakan" yang memberitahu database: "Buat tabel dengan kolom ID, Nama, Harga, dan Stok". Setiap kali Anda ingin menyimpan produk baru, Anda menggunakan cetakan ini untuk memastikan data tersimpan dengan format yang benar.

**Langkah 11: Buat Folder Models**
- Klik kanan pada folder CrudDemo
- Pilih "New Folder"
- Beri nama "Models"

====================================================================================================

**TUJUAN:** Kelas Product mendefinisikan struktur data produk dengan properti seperti ID, nama, harga, dan stok. Ini akan menjadi template untuk data yang disimpan di database.

**TEORI DASAR:** Kelas Product adalah entity model yang mendefinisikan struktur data produk. Property Id dengan tipe int akan menjadi primary key yang auto-increment. Property Name dan Description menggunakan string dengan default value empty string untuk menghindari null reference. Property Price menggunakan decimal untuk presisi tinggi dalam perhitungan uang, dan Stock menggunakan Stock menggunakan int untuk jumlah integer. Entity Framework akan secara otomatis membuat tabel dengan kolom yang sesuai dengan property types.

**PENJELASAN UNTUK PEMULA:** Kelas Product seperti "formulir" yang akan diisi untuk setiap produk. Bayangkan Anda membuat kartu inventaris barang - setiap kartu punya kolom: Nomor Urut (ID), Nama Barang, Deskripsi, Harga, dan Jumlah Stok. Property Id seperti "nomor urut" yang otomatis bertambah setiap ada produk baru. Property Name dan Description seperti "kolom teks" yang bisa diisi dengan kata-kata. Property Price seperti "kolom harga" yang harus diisi dengan angka (bisa desimal), dan Stock seperti "kolom jumlah" yang harus diisi dengan angka bulat.

**Langkah 12: Buat File Product.cs**
- Klik kanan pada folder Models
- Pilih "New File"
- Beri nama "Product.cs"
- Copy paste kode berikut:

```csharp
namespace CrudDemo.Models
{
    public class Product
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public decimal Price { get; set; }
        public int Stock { get; set; }
    }
}
```

### Konfigurasi Database

**TUJUAN:** Program.cs adalah file utama yang mengkonfigurasi aplikasi, termasuk menghubungkan database SQLite dengan aplikasi Blazor.

**TEORI DASAR:** Program.cs adalah entry point aplikasi .NET yang menggunakan top-level statements (fitur C# 9.0+). WebApplication.CreateBuilder() adalah builder pattern yang memungkinkan konfigurasi services dan middleware secara fluent. Dependency Injection (DI) container dikonfigurasi melalui builder.Services untuk mengelola lifetime dan dependencies antar komponen. Entity Framework DbContext diregistrasi sebagai scoped service, artinya satu instance akan digunakan per HTTP request.

**PENJELASAN UNTUK PEMULA:** Program.cs seperti "pusat kendali" atau "otak" dari aplikasi Anda. Bayangkan Anda membangun rumah - Program.cs adalah "denah utama" yang menunjukkan di mana letak kamar, dapur, dan kamar mandi. WebApplication.CreateBuilder() seperti "arsitek" yang akan membangun rumah sesuai denah. Dependency Injection seperti "sistem pipa" yang menghubungkan semua bagian rumah - air mengalir dari satu tempat ke tempat lain. Entity Framework diregistrasi seperti "menghubungkan pipa air" ke database.

**Langkah 13: Edit Program.cs**
- Di Visual Studio Code, buka file Program.cs
- Ganti seluruh isinya dengan kode berikut:

```csharp
using Microsoft.EntityFrameworkCore;
using CrudDemo.Data;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddRazorPages();
builder.Services.AddServerSideBlazor();

// Add DbContext
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlite(builder.Configuration.GetConnectionString("DefaultConnection")));

var app = builder.Build();

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();
app.UseRouting();

app.MapBlazorHub();
app.MapFallbackToPage("/_Host");

app.Run();
```

====================================================================================================

**TUJUAN:** File appsettings.json menyimpan konfigurasi aplikasi, termasuk string koneksi ke database SQLite yang akan dibuat otomatis.

**TEORI DASAR:** appsettings.json adalah file konfigurasi standar .NET yang menggunakan format JSON. Configuration system .NET memungkinkan aplikasi membaca setting dari berbagai sumber (JSON, environment variables, command line). Connection string adalah string yang berisi informasi untuk koneksi ke database, termasuk data source (lokasi file database), security settings, dan connection options. SQLite connection string "Data Source=app.db" akan membuat database file bernama app.db di root directory aplikasi.

**PENJELASAN UNTUK PEMULA:** appsettings.json seperti "buku petunjuk" atau "manual" yang memberitahu aplikasi cara bekerja. Bayangkan Anda membeli gadget baru - gadget itu punya "buku petunjuk" yang memberitahu cara mengatur bahasa, koneksi WiFi, dan pengaturan lainnya. Connection string seperti "alamat rumah" database - memberitahu aplikasi di mana database berada dan bagaimana cara mengaksesnya. "Data Source=app.db" artinya "database ada di file bernama app.db di folder yang sama dengan aplikasi".

**Langkah 14: Edit appsettings.json**
- Buka file appsettings.json
- Ganti isinya dengan:

```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Data Source=app.db"
  },
  "Logging": {
    "LogLevel": {
      "Default": "Information",
      "Microsoft.AspNetCore": "Warning"
    }
  },
  "AllowedHosts": "*"
}
```

====================================================================================================

**TUJUAN:** Membuat database fisik dari model yang telah didefinisikan. Migration membuat struktur tabel di database, dan update membuat database file SQLite.

**TEORI DASAR:** Entity Framework Migrations adalah sistem versioning database yang memungkinkan incremental updates pada database schema. Migration pertama (InitialCreate) akan membuat script SQL untuk membuat script SQL untuk membuat tabel Products berdasarkan model Product. Command `dotnet ef database update` akan menjalankan semua pending migrations dan membuat database file SQLite dengan struktur tabel yang sesuai. Migration system memungkinkan rollback dan forward compatibility dalam pengembangan database.

**PENJELASAN UNTUK PEMULA:** Migration seperti "rencana pembangunan" untuk database. Bayangkan Anda akan membangun gedung - Anda butuh "rencana arsitektur" yang menunjukkan berapa lantai, di mana letak lift, dan berapa kamar per lantai. Migration InitialCreate adalah "rencana lantai pertama" yang akan membuat tabel Products. Command `dotnet ef database update` seperti "mulai membangun" - komputer akan membaca rencana dan membuat database sesuai dengan yang Anda inginkan. Setiap kali ada perubahan, Anda buat "rencana baru" (migration baru).

**Langkah 15: Buat Database**
- Di terminal, ketik: `dotnet ef migrations add InitialCreate`
- Ketik: `dotnet ef database update`
- Tunggu hingga proses selesai

### Membuat Service

**TUJUAN:** Folder Services akan menyimpan kelas-kelas yang menangani logika bisnis aplikasi, seperti operasi CRUD untuk produk.

**TEORI DASAR:** Service layer adalah architectural pattern yang memisahkan business logic dari presentation layer (UI). Services mengimplementasikan Single Responsibility Principle dimana setiap service memiliki tanggung jawab spesifik. Dalam konteks CRUD, ProductService akan menangani semua operasi database untuk entity Product. Service layer memungkinkan reusability, testability, dan maintainability yang lebih baik karena business logic terpisah dari UI logic.

**PENJELASAN UNTUK PEMULA:** Service layer seperti "departemen khusus" dalam perusahaan. Bayangkan restoran - ada departemen dapur yang menangani masakan, departemen pelayan yang menangani customer, dan departemen kasir yang menangani pembayaran. Setiap departemen punya tugas spesifik dan tidak campur aduk. Folder Services adalah "departemen khusus" yang menangani semua logika bisnis (seperti menambah, mengedit, menghapus produk) terpisah dari tampilan website. Ini membuat aplikasi lebih terorganisir dan mudah diperbaiki.

**Langkah 16: Buat Folder Services**
- Klik kanan pada folder CrudDemo
- Pilih "New Folder"
- Beri nama "Services"

====================================================================================================

**TUJUAN:** ProductService berisi semua logika untuk mengelola data produk (Create, Read, Update, Delete) dan berkomunikasi dengan database melalui Entity Framework.

**TEORI DASAR:** ProductService mengimplementasikan interface IProductService yang mendefinisikan contract untuk operasi CRUD. Interface segregation principle memastikan bahwa client hanya bergantung pada method yang benar-benar dibutuhkan. Service menggunakan async/await pattern untuk operasi database yang I/O intensive. Validation logic diterapkan sebelum operasi database untuk memastikan data integrity. Service juga mengimplementasikan error handling dan logging untuk debugging dan monitoring.

**PENJELASAN UNTUK PEMULA:** ProductService seperti "karyawan khusus" yang menangani semua urusan produk. Bayangkan ada karyawan bernama Pak Product yang tugasnya: menambah produk baru, melihat daftar produk, mengubah data produk, dan menghapus produk. Interface IProductService seperti "kontrak kerja" yang memberitahu Pak Product apa saja yang harus bisa dilakukan. Async/await seperti "cara kerja yang efisien" - Pak Product bisa mengerjakan tugas lain sambil menunggu database selesai. Validation logic seperti "pemeriksaan kualitas" - memastikan data yang masuk sudah benar sebelum disimpan.

**Langkah 17: Buat File ProductService.cs**
- Klik kanan pada folder Services
- Pilih "New File"
- Beri nama "ProductService.cs"
- Copy paste kode berikut:

```csharp
using CrudDemo.Data;
using CrudDemo.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.JSInterop;

namespace CrudDemo.Services
{
    public interface IProductService
    {
        Task<List<Product>> GetProductsAsync();
        Task<Product> AddProductAsync(Product product);
        Task<bool> UpdateProductAsync(int productId, Product product);
        Task<bool> DeleteProductAsync(int productId);
        Task<bool> ConfirmDeleteAsync();
        Task<bool> AddProductWithValidationAsync(Product product);
        Task<bool> UpdateProductWithValidationAsync(int productId, Product product);
        Task<bool> DeleteProductWithConfirmationAsync(int productId);
        Product CreateNewProduct();
        Product CreateProductCopy(Product product);
        
        // Methods for page state management
        Task<bool> AddProductAndRefreshAsync(Product product, Action<Product> resetNewProduct, Action<bool> setShowAddForm, Action refreshProducts);
        void CancelAddProduct(Action<Product> resetNewProduct, Action<bool> setShowAddForm);
        void StartEditProduct(Product product, Action<Product> setEditingProduct);
        Task<bool> SaveEditAndRefreshAsync(int productId, Product editingProduct, Action clearEditingProduct, Action refreshProducts);
        void CancelEditProduct(Action clearEditingProduct);
        Task<bool> DeleteProductAndRefreshAsync(int productId, Action refreshProducts);
    }

    public class ProductService : IProductService
    {
        private readonly AppDbContext _context;
        private readonly IJSRuntime _jsRuntime;

        public ProductService(AppDbContext context, IJSRuntime jsRuntime)
        {
            _context = context;
            _jsRuntime = jsRuntime;
        }

        public async Task<List<Product>> GetProductsAsync()
        {
            return await _context.Products.ToListAsync();
        }

        public async Task<Product> AddProductAsync(Product product)
        {
            if (string.IsNullOrWhiteSpace(product.Name) || product.Price <= 0 || product.Stock < 0)
                throw new ArgumentException("Invalid product data");

            _context.Products.Add(product);
            await _context.SaveChangesAsync();
            return product;
        }

        public async Task<bool> UpdateProductAsync(int productId, Product product)
        {
            var existingProduct = await _context.Products.FindAsync(productId);
            if (existingProduct == null)
                return false;

            existingProduct.Name = product.Name;
            existingProduct.Price = product.Price;
            existingProduct.Stock = product.Stock;
            
            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<bool> DeleteProductAsync(int productId)
        {
            var product = await _context.Products.FindAsync(productId);
            if (product == null)
                return false;

            _context.Products.Remove(product);
            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<bool> ConfirmDeleteAsync()
        {
            return await _jsRuntime.InvokeAsync<bool>("confirm", "Are you sure you want to delete this product?");
        }

        public async Task<bool> AddProductWithValidationAsync(Product product)
        {
            try
            {
                await AddProductAsync(product);
                return true;
            }
            catch (ArgumentException ex)
            {
                Console.WriteLine($"Validation error: {ex.Message}");
                return false;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Unexpected error: {ex.Message}");
                return false;
            }
        }

        public async Task<bool> UpdateProductWithValidationAsync(int productId, Product product)
        {
            try
            {
                return await UpdateProductAsync(productId, product);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Update error: {ex.Message}");
                return false;
            }
        }

        public async Task<bool> DeleteProductWithConfirmationAsync(int productId)
        {
            if (await ConfirmDeleteAsync())
            {
                return await DeleteProductAsync(productId);
            }
            return false;
        }

        public Product CreateNewProduct()
        {
            return new Product
            {
                Name = string.Empty,
                Description = string.Empty,
                Price = 0,
                Stock = 0
            };
        }

        public Product CreateProductCopy(Product product)
        {
            return new Product
            {
                Id = product.Id,
                Name = product.Name,
                Description = product.Description,
                Price = product.Price,
                Stock = product.Stock
            };
        }

        // Implementation of page state management methods
        public async Task<bool> AddProductAndRefreshAsync(Product product, Action<Product> resetNewProduct, Action<bool> setShowAddForm, Action refreshProducts)
        {
            try
            {
                await AddProductAsync(product);
                resetNewProduct(CreateNewProduct());
                setShowAddForm(false);
                refreshProducts();
                return true;
            }
            catch
            {
                return false;
            }
        }

        public void CancelAddProduct(Action<Product> resetNewProduct, Action<bool> setShowAddForm)
        {
            resetNewProduct(CreateNewProduct());
            setShowAddForm(false);
        }

        public void StartEditProduct(Product product, Action<Product> setEditingProduct)
        {
            setEditingProduct(CreateProductCopy(product));
        }

        public async Task<bool> SaveEditAndRefreshAsync(int productId, Product editingProduct, Action clearEditingProduct, Action refreshProducts)
        {
            try
            {
                var success = await UpdateProductAsync(productId, editingProduct);
                if (success)
                {
                    clearEditingProduct();
                    refreshProducts();
                }
                return success;
            }
            catch
            {
                return false;
            }
        }

        public void CancelEditProduct(Action clearEditingProduct)
        {
            clearEditingProduct();
        }

        public async Task<bool> DeleteProductAndRefreshAsync(int productId, Action refreshProducts)
        {
            try
            {
                var success = await DeleteProductWithConfirmationAsync(productId);
                if (success)
                {
                    refreshProducts();
                }
                return success;
            }
            catch
            {
                return false;
            }
        }
    }
}
```

====================================================================================================

**TUJUAN:** ProductPageService mengelola state halaman dan berkoordinasi dengan ProductService untuk operasi CRUD, memisahkan logika bisnis dari logika UI.

**TEORI DASAR:** ProductPageService adalah state management service yang mengelola UI state seperti form visibility, editing mode, dan data loading. Service ini mengimplementasikan Facade pattern dengan menyediakan simplified interface untuk UI components. State management memisahkan concerns antara data persistence (ProductService) dan UI presentation, memungkinkan UI components fokus pada rendering dan user interaction. Service menggunakan callback pattern untuk notifikasi state changes ke UI components.

**PENJELASAN UNTUK PEMULA:** ProductPageService seperti "manajer halaman" yang mengatur apa yang ditampilkan di website. Bayangkan ada manajer bernama Bu Halaman yang tugasnya: memutuskan kapan form tambah produk ditampilkan, kapan mode edit aktif, dan kapan data perlu di-refresh. Facade pattern seperti "resepsionis" - Bu Halaman adalah orang pertama yang ditemui UI, dan dia yang akan menghubungkan ke bagian lain (seperti ProductService). State management seperti "mengatur lampu" - memastikan lampu yang tepat menyala pada waktu yang tepat (form muncul saat dibutuhkan, mode edit aktif saat tombol edit diklik).

**Langkah 18: Buat File ProductPageService.cs**
- Klik kanan pada folder Services
- Pilih "New File"
- Beri nama "ProductPageService.cs"
- Copy paste kode berikut:

```csharp
using CrudDemo.Models;

namespace CrudDemo.Services
{
    public interface IProductPageService
    {
        List<Product>? ProductList { get; set; }
        Product NewProduct { get; set; }
        Product? EditingProduct { get; set; }
        bool ShowAddForm { get; set; }
        
        Task LoadProducts(Action? onStateChanged = null);
        Task AddProduct(Action? onStateChanged = null);
        void CancelAdd(Action? onStateChanged = null);
        void StartEdit(Product product, Action? onStateChanged = null);
        Task SaveEdit(int productId, Action? onStateChanged = null);
        void CancelEdit(Action? onStateChanged = null);
        Task DeleteProduct(int productId, Action? onStateChanged = null);
    }

    public class ProductPageService : IProductPageService
    {
        private readonly IProductService _productService;

        public ProductPageService(IProductService productService)
        {
            _productService = productService;
        }

        public List<Product>? ProductList { get; set; }
        public Product NewProduct { get; set; } = new();
        public Product? EditingProduct { get; set; }
        public bool ShowAddForm { get; set; }

        public async Task LoadProducts(Action? onStateChanged = null)
        {
            ProductList = await _productService.GetProductsAsync();
            onStateChanged?.Invoke();
        }

        public async Task AddProduct(Action? onStateChanged = null)
        {
            await _productService.AddProductAndRefreshAsync(
                NewProduct,
                (product) => NewProduct = product,
                (show) => ShowAddForm = show,
                () => LoadProducts(onStateChanged)
            );
        }

        public void CancelAdd(Action? onStateChanged = null)
        {
            _productService.CancelAddProduct(
                (product) => NewProduct = product,
                (show) => ShowAddForm = show
            );
            onStateChanged?.Invoke();
        }

        public void StartEdit(Product product, Action? onStateChanged = null)
        {
            _productService.StartEditProduct(product, (product) => EditingProduct = product);
            onStateChanged?.Invoke();
        }

        public async Task SaveEdit(int productId, Action? onStateChanged = null)
        {
            if (EditingProduct == null) return;
            
            await _productService.SaveEditAndRefreshAsync(
                productId,
                EditingProduct,
                () => EditingProduct = null,
                () => LoadProducts(onStateChanged)
            );
        }

        public void CancelEdit(Action? onStateChanged = null)
        {
            _productService.CancelEditProduct(() => EditingProduct = null);
            onStateChanged?.Invoke();
        }

        public async Task DeleteProduct(int productId, Action? onStateChanged = null)
        {
            await _productService.DeleteProductAndRefreshAsync(productId, () => LoadProducts(onStateChanged));
        }
    }
}
```

====================================================================================================

**TUJUAN:** Mendaftarkan service yang telah dibuat ke dalam dependency injection container, sehingga bisa digunakan di seluruh aplikasi Blazor.

**TEORI DASAR:** Dependency Injection (DI) adalah design pattern yang memungkinkan loose coupling antara components dengan menyediakan dependencies dari external source. .NET DI container mengelola lifetime dan instantiation dari registered services. AddScoped<T>() mendaftarkan service dengan scoped lifetime, artinya satu instance akan dibuat per HTTP request. Interface-based registration memungkinkan loose coupling dimana components bergantung pada abstractions (interfaces) bukan concrete implementations.

**PENJELASAN UNTUK PEMULA:** Dependency Injection seperti "sistem distribusi" yang memberikan apa yang dibutuhkan setiap bagian aplikasi. Bayangkan restoran - ada "gudang bahan" yang menyediakan sayuran, daging, dan bumbu ke dapur. Setiap kali ada pesanan, dapur bisa minta bahan yang dibutuhkan dari gudang. AddScoped<T>() seperti "mendaftarkan karyawan baru" - memberitahu sistem: "Setiap ada customer baru (HTTP request), buat karyawan baru untuk melayani customer itu". Interface-based registration seperti "kontrak standar" - semua karyawan harus bisa melakukan tugas yang sama, tapi cara kerjanya bisa berbeda-beda.

**Langkah 19: Edit Program.cs untuk Register Services**
- Buka file Program.cs
- Tambahkan baris ini setelah AddDbContext:
  ```csharp
  builder.Services.AddScoped<IProductService, ProductService>();
  builder.Services.AddScoped<IProductPageService, ProductPageService>();
  ```

### Membuat Halaman CRUD

**TUJUAN:** Halaman Home memberikan pengguna landing page yang menarik dan link ke halaman utama aplikasi CRUD.

**TEORI DASAR:** Blazor Razor components adalah file .razor yang menggabungkan HTML markup dengan C# code. @page directive mendefinisikan routing untuk component, dimana "/" adalah root route. @using directive mengimport namespace yang diperlukan, dan @inject directive melakukan dependency injection untuk services. Component lifecycle dimulai dengan OnInitializedAsync() yang dipanggil setelah component di-render pertama kali. HTML markup dapat menggunakan C# expressions dengan syntax @{}.

**PENJELASAN UNTUK PEMULA:** Blazor Razor components seperti "halaman website yang pintar" yang bisa menampilkan konten dinamis. Bayangkan Anda membuat kartu ucapan - ada bagian yang statis (seperti "Selamat Ulang Tahun") dan ada bagian yang bisa berubah (seperti nama orang). @page directive seperti "alamat rumah" - memberitahu website: "Halaman ini bisa diakses di alamat / (halaman utama)". @using dan @inject seperti "mengundang tamu" - memberitahu halaman: "Kamu bisa menggunakan service ini dan service itu". OnInitializedAsync() seperti "ritual pembukaan" - hal yang dilakukan setiap kali halaman pertama kali dibuka.

**Langkah 20: Edit Home.razor**
- Buka file Pages/Home.razor
- Ganti seluruh isinya dengan:

```razor
@page "/"
@using CrudDemo.Services
@using CrudDemo.Models
@inject IProductPageService ProductPageService

<PageTitle>Home</PageTitle>

<h1>Selamat Datang di Sistem CRUD</h1>

<p>Ini adalah sistem manajemen produk sederhana.</p>

<div class="mt-4">
    <a href="/products" class="btn btn-primary">Lihat Produk</a>
</div>
```

====================================================================================================

**TUJUAN:** Halaman Products adalah inti dari aplikasi CRUD, menampilkan tabel produk dan form untuk menambah, mengedit, dan menghapus produk.

**TEORI DASAR:** Products.razor adalah complex component yang mengimplementasikan CRUD operations dengan reactive UI. EditForm component dari Blazor menyediakan form validation dan data binding. @onclick event handlers menggunakan lambda expressions untuk method calls. Conditional rendering dengan @if statements memungkinkan dynamic UI berdasarkan state. Table rendering menggunakan @foreach loop untuk iterate melalui collection data. Component state management menggunakan injected services untuk data persistence dan UI updates.

**PENJELASAN UNTUK PEMULA:** Products.razor seperti "halaman utama" yang menampilkan semua produk dan memungkinkan Anda mengelolanya. Bayangkan Anda membuat dashboard admin - ada tabel yang menampilkan data, ada tombol untuk menambah data baru, dan ada tombol untuk mengedit/menghapus data yang sudah ada. EditForm seperti "formulir pintar" yang otomatis memvalidasi data yang Anda masukkan. @onclick seperti "mendengarkan klik" - setiap kali tombol diklik, aplikasi tahu apa yang harus dilakukan. Conditional rendering seperti "mengatur lampu" - form tambah produk hanya muncul saat tombol "Add New Product" diklik.

**Langkah 21: Buat File Products.razor**
- Klik kanan pada folder Pages
- Pilih "New File"
- Beri nama "Products.razor"
- Copy paste kode berikut:

```razor
@page "/products"
@using CrudDemo.Models
@using CrudDemo.Services
@inject IProductPageService ProductPageService

<PageTitle>Products - Blazor CRUD Demo</PageTitle>

<div class="container">
    <div class="d-flex justify-content-between align-items-center mb-4">
        <h2>Product Management</h2>
        <button class="btn btn-primary" @onclick="() => ProductPageService.ShowAddForm = true">
            <span class="oi oi-plus"></span> Add New Product
        </button>
    </div>

    @if (ProductPageService.ShowAddForm)
    {
        <div class="card mb-4">
            <div class="card-header">
                <h5>Add New Product</h5>
            </div>
            <div class="card-body">
                <EditForm Model="@ProductPageService.NewProduct" OnValidSubmit="() => ProductPageService.AddProduct(StateHasChanged)">
                    <DataAnnotationsValidator />
                    <ValidationSummary />

                    <div class="row">
                        <div class="col-md-6">
                            <div class="form-group">
                                <label for="name">Name *</label>
                                <InputText id="name" class="form-control" @bind-Value="ProductPageService.NewProduct.Name" />
                                <ValidationMessage For="@(() => ProductPageService.NewProduct.Name)" />
                            </div>
                        </div>
                        <div class="col-md-3">
                            <div class="form-group">
                                <label for="price">Price *</label>
                                <InputNumber id="price" class="form-control" @bind-Value="ProductPageService.NewProduct.Price" />
                                <ValidationMessage For="@(() => ProductPageService.NewProduct.Price)" />
                            </div>
                        </div>
                        <div class="col-md-3">
                            <div class="form-group">
                                <label for="stock">Stock *</label>
                                <InputNumber id="stock" class="form-control" @bind-Value="ProductPageService.NewProduct.Stock" />
                                <ValidationMessage For="@(() => ProductPageService.NewProduct.Stock)" />
                            </div>
                        </div>
                    </div>

                    <div class="mt-3">
                        <button type="submit" class="btn btn-success">Save Product</button>
                        <button type="button" class="btn btn-secondary ms-2" @onclick="() => ProductPageService.CancelAdd(StateHasChanged)">Cancel</button>
                    </div>
                </EditForm>
            </div>
        </div>
    }

    @if (ProductPageService.ProductList == null)
    {
        <div class="text-center">
            <div class="spinner-border" role="status">
                <span class="visually-hidden">Loading...</span>
            </div>
        </div>
    }
    else
    {
        <div class="table-responsive">
            <table class="table table-striped table-hover">
                <thead class="table-dark">
                    <tr>
                        <th>ID</th>
                        <th>Name</th>
                        <th>Price</th>
                        <th>Stock</th>
                        <th>Actions</th>
                    </tr>
                </thead>
                <tbody>
                    @foreach (var product in ProductPageService.ProductList)
                    {
                        <tr>
                            <td>@product.Id</td>
                            <td>
                                @if (ProductPageService.EditingProduct?.Id == product.Id)
                                {
                                    <InputText class="form-control form-control-sm" @bind-Value="ProductPageService.EditingProduct.Name" />
                                }
                                else
                                {
                                    @product.Name
                                }
                            </td>
                            <td>
                                @if (ProductPageService.EditingProduct?.Id == product.Id)
                                {
                                    <InputNumber class="form-control form-control-sm" @bind-Value="ProductPageService.EditingProduct.Price" />
                                }
                                else
                                {
                                    @product.Price.ToString("C")
                                }
                            </td>
                            <td>
                                @if (ProductPageService.EditingProduct?.Id == product.Id)
                                {
                                    <InputNumber class="form-control form-control-sm" @bind-Value="ProductPageService.EditingProduct.Stock" />
                                }
                                else
                                {
                                    @product.Stock
                                }
                            </td>
                            <td>
                                @if (ProductPageService.EditingProduct?.Id == product.Id)
                                {
                                    <button class="btn btn-success btn-sm me-1" @onclick="() => ProductPageService.SaveEdit(product.Id, StateHasChanged)">
                                        <span class="oi oi-check"></span>
                                    </button>
                                    <button class="btn btn-secondary btn-sm" @onclick="() => ProductPageService.CancelEdit(StateHasChanged)">
                                        <span class="oi oi-x"></span>
                                    </button>
                                }
                                else
                                {
                                    <button class="btn btn-warning btn-sm me-1" @onclick="() => ProductPageService.StartEdit(product, StateHasChanged)">
                                        <span class="oi oi-pencil"></span>
                                    </button>
                                    <button class="btn btn-danger btn-sm" @onclick="() => ProductPageService.DeleteProduct(product.Id, StateHasChanged)">
                                        <span class="oi oi-trash"></span>
                                    </button>
                                }
                            </td>
                        </tr>
                    }
                </tbody>
            </table>
        </div>
    }
</div>

@code {
    protected override async Task OnInitializedAsync()
    {
        await ProductPageService.LoadProducts(StateHasChanged);
    }
}
```

### Styling dan UI

**TUJUAN:** MainLayout menentukan struktur dasar semua halaman aplikasi, termasuk sidebar navigation dan area konten utama.

**TEORI DASAR:** MainLayout adalah layout component yang menggunakan LayoutComponentBase sebagai base class. Layout components mendefinisikan common structure yang akan digunakan oleh multiple pages. @Body directive adalah placeholder yang akan di-replace dengan content dari child component. Layout inheritance memungkinkan consistent UI structure across application. CSS classes dan styling dapat diterapkan pada layout untuk responsive design dan visual consistency.

**PENJELASAN UNTUK PEMULA:** MainLayout seperti "kerangka rumah" atau "template" yang akan digunakan oleh semua halaman. Bayangkan Anda membuat album foto - setiap halaman album punya header yang sama (judul album), footer yang sama (nomor halaman), dan area konten yang berbeda (foto-foto). @Body directive seperti "area kosong" yang akan diisi dengan konten spesifik setiap halaman. Layout inheritance seperti "menggunakan template yang sama" - semua halaman akan punya header, sidebar, dan footer yang sama, tapi konten di tengah bisa berbeda-beda.

**Langkah 22: Edit MainLayout.razor**
- Buka file Shared/MainLayout.razor
- Ganti seluruh isinya dengan:

```razor
@inherits LayoutComponentBase

<div class="page">
    <div class="sidebar">
        <NavMenu />
    </div>

    <main>
        <div class="top-row px-4">
            <a href="https://docs.microsoft.com/aspnet/" target="_blank">About</a>
        </div>

        <article class="content px-4">
            @Body
        </article>
    </main>
</div>
```

====================================================================================================

**TUJUAN:** NavMenu memberikan navigasi antar halaman aplikasi, memungkinkan pengguna berpindah antara Home dan Products dengan mudah.

**TEORI DASAR:** NavMenu adalah navigation component yang menggunakan NavLink component dari Blazor untuk routing. NavLinkMatch.All memastikan link aktif ketika route exact match. Component state management menggunakan private fields dan methods untuk toggle functionality. CSS classes dinamis memungkinkan responsive navigation dengan collapse/expand behavior. Navigation menu mengikuti accessibility guidelines dengan proper ARIA labels dan keyboard navigation support.

**PENJELASAN UNTUK PEMULA:** NavMenu seperti "menu navigasi" atau "daftar isi" yang memungkinkan Anda berpindah antar halaman. Bayangkan website seperti buku - NavMenu adalah "daftar isi" yang menunjukkan halaman mana saja yang tersedia dan halaman mana yang sedang Anda buka. NavLink seperti "tombol pintar" yang tahu halaman mana yang sedang aktif. Toggle functionality seperti "tombol on/off" - menu bisa diperluas atau dikecilkan sesuai kebutuhan. Responsive navigation seperti "menu yang menyesuaikan ukuran layar" - di layar kecil menu akan collapse, di layar besar akan expand.

**Langkah 23: Edit NavMenu.razor**
- Buka file Shared/NavMenu.razor
- Ganti seluruh isinya dengan:

```razor
﻿<div class="top-row ps-3 navbar navbar-dark">
    <div class="container-fluid">
        <a class="navbar-brand" href="">CrudDemo</a>
        <button title="Navigation menu" class="navbar-toggler" @onclick="ToggleNavMenu">
            <span class="navbar-toggler-icon"></span>
        </button>
    </div>
</div>

<div class="@NavMenuCssClass nav-scrollable" @onclick="ToggleNavMenu">
    <nav class="flex-column">
        <div class="nav-item px-3">
            <NavLink class="nav-link" href="" Match="NavLinkMatch.All">
                <span class="oi oi-home" aria-hidden="true"></span> Home
            </NavLink>
        </div>
        <div class="nav-item px-3">
            <NavLink class="nav-link" href="products">
                <span class="oi oi-list" aria-hidden="true"></span> Products
            </NavLink>
        </div>
    </nav>
</div>

@code {
    private bool collapseNavMenu = true;

    private string? NavMenuCssClass => collapseNavMenu ? "collapse" : null;

    private void ToggleNavMenu()
    {
        collapseNavMenu = !collapseNavMenu;
    }
}
```

====================================================================================================

**TUJUAN:** CSS styling memberikan tampilan yang menarik dan profesional pada aplikasi, termasuk styling untuk tabel, form, dan tombol-tombol.

**TEORI DASAR:** CSS (Cascading Style Sheets) adalah styling language yang mendefinisikan visual presentation dari HTML elements. CSS selectors memungkinkan targeting specific elements berdasarkan tag names, classes, dan IDs. CSS properties seperti color, background, border, dan spacing mengontrol visual appearance. CSS classes dapat dikombinasikan untuk create reusable styles. Responsive design menggunakan media queries dan flexible layouts. CSS juga mendukung animations, transitions, dan pseudo-classes untuk interactive states.

**PENJELASAN UNTUK PEMULA:** CSS seperti "cat dan dekorasi" untuk website Anda. Bayangkan HTML seperti "kerangka rumah" - CSS adalah "cat, wallpaper, dan furniture" yang membuat rumah terlihat indah dan nyaman. CSS selectors seperti "alamat rumah" - memberitahu CSS: "Rumah dengan alamat ini (class atau ID tertentu) harus dicat dengan warna ini". CSS properties seperti "daftar dekorasi" - warna apa, ukuran apa, jarak antar elemen berapa. Responsive design seperti "rumah yang menyesuaikan ukuran penghuni" - di layar kecil akan compact, di layar besar akan luas.

**Langkah 24: Edit site.css**
- Buka file wwwroot/css/site.css
- Ganti seluruh isinya dengan:

```css
@import url('open-iconic/font/css/open-iconic-bootstrap.min.css');

html, body {
    font-family: 'Helvetica Neue', Helvetica, Arial, sans-serif;
}

h1:focus {
    outline: none;
}

a, .btn-link {
    color: #0071c1;
}

.btn-primary {
    color: #fff;
    background-color: #1b6ec2;
    border-color: #1861ac;
}

.btn:focus, .btn:active:focus, .btn-link.nav-link:focus, .form-control:focus, .form-check-input:focus {
    box-shadow: 0 0 0 0.1rem white, 0 0 0 0.25rem #258cfb;
}

.content {
    padding-top: 1.1rem;
}

.valid.modified:not([type=checkbox]) {
    outline: 1px solid #26b050;
}

.invalid {
    outline: 1px solid red;
}

.validation-message {
    color: red;
}

#blazor-error-ui {
    background: lightyellow;
    bottom: 0;
    box-shadow: 0 -1px 2px rgba(0, 0, 0, 0.2);
    display: none;
    left: 0;
    padding: 0.6rem 1.25rem 0.7rem 1.25rem;
    position: fixed;
    width: 100%;
    z-index: 1000;
}

    #blazor-error-ui .dismiss {
        cursor: pointer;
        position: absolute;
        right: 0.75rem;
        top: 0.5rem;
    }

.blazor-error-boundary {
    background: url(data:image/svg+xml;base64,PHN2ZyB3aWR0aD0iNTYiIGhlaWdodD0iNDkiIHZpZXdCb3g9IjAgMCA1NiA0OSIgZmlsbD0ibm9uZSIgeG1sbnM9Imh0dHA6Ly93d3cudzMub3JnLzIwMDAvc3ZnIj4KPGNpcmNsZSBjeD0iMjgiIGN5PSIyOCIgcj0iMjgiIGZpbGw9IiNGRkU4QjQiLz4KPHBhdGggZD0iTTI4IDhDMTUuMiA4IDUgMTguMiA1IDMxQzUgNDMuOCAxNS4yIDU0IDI4IDU0QzQwLjggNTQgNTEgNDMuOCA1MSAzMUM1MSAxOC4yIDQwLjggOCAyOCA4WiIgZmlsbD0iIzU1QjNFNSIvPgo8cGF0aCBkPSJNMzAgMzBIMjZWMjZIMzBWMzBaIiBmaWxsPSJGRkZGRkYiLz4KPHBhdGggZD0iTTI2IDM0SDMwVjM4SDI2VjM0WiIgZmlsbD0iI0ZGRkZGRiIvPgo8L3N2Zz4K) no-repeat 1rem 1.4rem;
    padding: 1rem;
    margin-bottom: 1rem;
}

    .blazor-error-boundary::after {
        content: "An error has occurred."
    }

.loading-progress {
    position: relative;
    display: block;
    width: 8rem;
    height: 8rem;
    margin: 2rem auto;
}

    .loading-progress circle {
        fill: none;
        stroke: #e0e0e0;
        stroke-width: 0.6rem;
        transform-origin: 50% 50%;
        transform: rotate(-90deg);
    }

        .loading-progress circle:last-child {
            stroke: #1b6ec2;
            stroke-dasharray: calc(3.141 * var(--blazor-load-percentage, 0%) * 0.8), 500%;
            transition: stroke-dasharray 0.05s ease-in-out;
        }

.loading-progress-text {
    position: absolute;
    text-align: center;
    font-weight: bold;
    inset: calc(50% - 1rem);
}

.loading-progress-text:after {
    content: var(--blazor-load-percentage-text, "Loading");
}

/* Custom styles for our CRUD app */
.table th {
    background-color: #f8f9fa;
    border-top: 2px solid #dee2e6;
}

.btn-sm {
    padding: 0.25rem 0.5rem;
    font-size: 0.875rem;
}

.card {
    border: 1px solid #dee2e6;
    border-radius: 0.375rem;
}

.card-header {
    background-color: #f8f9fa;
    border-bottom: 1px solid #dee2e6;
}
```

### Testing dan Menjalankan Aplikasi

**TUJUAN:** Build project memastikan semua kode dapat dikompilasi dengan benar dan tidak ada error syntax atau dependency yang hilang.

**TEORI DASAR:** Build process adalah tahap dimana source code dikompilasi menjadi executable application. .NET compiler (Roslyn) melakukan syntax checking, type checking, dan dependency resolution. Build process memvalidasi bahwa semua references dan packages tersedia dan compatible. Successful build menghasilkan assembly files (.dll) yang dapat dijalankan oleh .NET runtime. Build errors memberikan feedback tentang syntax issues, missing dependencies, atau type mismatches yang perlu diperbaiki sebelum aplikasi dapat dijalankan.

**PENJELASAN UNTUK PEMULA:** Build process seperti "memasak" kode yang Anda tulis menjadi aplikasi yang bisa dijalankan. Bayangkan Anda menulis resep dalam bahasa Indonesia - build process adalah "memasak" resep itu menjadi makanan yang bisa dimakan. Compiler seperti "koki" yang akan memeriksa apakah semua bahan tersedia, apakah resep sudah benar, dan apakah ada yang kurang. Build errors seperti "pesan dari koki" - "Bahan X tidak ada", "Resep Y salah", atau "Ada yang kurang". Hanya setelah semua benar, aplikasi bisa dijalankan.

**Langkah 25: Build Project**
- Di terminal, ketik: `dotnet build`
- Tunggu hingga proses build selesai
- Pastikan tidak ada error

====================================================================================================

**TUJUAN:** Menjalankan aplikasi memungkinkan Anda melihat hasil kerja dalam browser dan menguji semua fitur yang telah dibuat.

**TEORI DASAR:** `dotnet run` command menjalankan aplikasi dalam development mode dengan hot reload capabilities. Development server (Kestrel) akan start dan listen pada configured port. HTTPS endpoint memungkinkan secure communication antara browser dan server. Development environment menyediakan detailed error messages dan debugging information. Hot reload memungkinkan code changes tanpa restart aplikasi, mempercepat development cycle. Browser akan render Blazor application yang berjalan di server dengan real-time communication melalui SignalR.

**PENJELASAN UNTUK PEMULA:** `dotnet run` seperti "menyalakan mesin" aplikasi Anda. Bayangkan Anda sudah selesai memasak - sekarang waktunya "membuka restoran" dan melayani customer. Development server seperti "restoran" yang buka dan siap melayani. Port seperti "alamat restoran" - customer (browser) harus tahu alamat mana yang harus dikunjungi. Hot reload seperti "restoran yang bisa berubah menu tanpa tutup" - Anda bisa mengubah kode dan langsung lihat hasilnya tanpa restart aplikasi. Browser akan menampilkan website yang sudah jadi dan siap digunakan!

**Langkah 26: Jalankan Aplikasi**
- Di terminal, ketik: `dotnet run`
- Tunggu hingga aplikasi berjalan
- Buka browser dan kunjungi: https://localhost:5001

====================================================================================================

**TUJUAN:** Testing fitur CRUD memastikan semua operasi (Create, Read, Update, Delete) berfungsi dengan baik dan data tersimpan dengan benar di database.

**TEORI DASAR:** Testing adalah proses validasi bahwa aplikasi berfungsi sesuai dengan requirements dan specifications. CRUD testing memverifikasi Create (insert data), Read (retrieve data), Update (modify data), dan Delete (remove data) operations. Functional testing memastikan business logic bekerja dengan benar. Data persistence testing memverifikasi bahwa data tersimpan dan dapat di-retrieve dari database. User acceptance testing memastikan UI/UX berfungsi sesuai dengan user expectations. Testing membantu identify bugs, performance issues, dan usability problems sebelum production deployment.

**PENJELASAN UNTUK PEMULA:** Testing seperti "uji coba" atau "quality control" untuk memastikan aplikasi bekerja dengan baik. Bayangkan Anda sudah selesai membangun rumah - sebelum ditinggali, Anda harus "test" apakah semua lampu menyala, semua keran mengalir, dan semua pintu bisa dibuka/tutup. CRUD testing seperti "menguji semua fitur dasar" - apakah bisa menambah data baru, melihat data yang ada, mengubah data, dan menghapus data. Data persistence testing seperti "menguji lemari penyimpanan" - apakah data yang disimpan benar-benar tersimpan dan bisa diambil kembali. Testing membantu menemukan masalah sebelum aplikasi digunakan orang lain.

**Langkah 27: Test Fitur CRUD**
- Klik menu "Products"
- Klik "Add New Product"
- Isi form dengan data produk
- Klik "Save Product"
- Test fitur Edit dan Delete

### Troubleshooting

**TUJUAN:** Jika ada error build, langkah ini akan membersihkan cache dan dependency yang bermasalah, kemudian mencoba build ulang.

**TEORI DASAR:** Build errors dapat disebabkan oleh corrupted cache, dependency conflicts, atau incomplete package installations. `dotnet restore` melakukan fresh download dan installation dari NuGet packages. Removing obj/ and bin/ folders menghapus compiled artifacts dan intermediate files yang mungkin corrupted. Clean build memastikan semua dependencies di-resolve ulang dan code di-compile dari awal. Troubleshooting build issues memerlukan systematic approach: identify error messages, check dependencies, clean environment, dan rebuild step by step.

**PENJELASAN UNTUK PEMULA:** Build errors seperti "masalah dalam memasak" yang perlu diperbaiki sebelum makanan bisa disajikan. Bayangkan ada masalah di dapur - mungkin ada bahan yang rusak, atau ada alat yang tidak berfungsi. `dotnet restore` seperti "membeli ulang semua bahan" - memastikan semua bahan segar dan berkualitas baik. Removing obj/ dan bin/ folders seperti "membersihkan dapur" - membuang semua sisa-sisa yang mungkin menyebabkan masalah. Clean build seperti "memasak ulang dari awal" - memastikan semua proses berjalan dengan bersih dan benar.

**Langkah 28: Jika Ada Error Build**
- Pastikan semua package terinstall: `dotnet restore`
- Hapus folder obj dan bin: `rm -rf obj bin`
- Build ulang: `dotnet build`

====================================================================================================

**TUJUAN:** Jika ada masalah dengan database, langkah ini akan menghapus database yang bermasalah dan membuat ulang dari awal.

**TEORI DASAR:** Database errors dapat disebabkan oleh corrupted database file, schema mismatches, atau migration conflicts. SQLite database disimpan sebagai single file yang dapat menjadi corrupted karena disk issues atau incomplete writes. Removing database file memungkinkan Entity Framework untuk create fresh database dengan current schema. `dotnet ef database update` akan apply semua pending migrations dan create database structure yang sesuai dengan current model definitions. Database recreation adalah common troubleshooting step dalam development environment.

**PENJELASAN UNTUK PEMULA:** Database errors seperti "masalah dengan lemari penyimpanan" yang perlu diperbaiki. Bayangkan lemari es Anda rusak - makanan di dalamnya mungkin sudah tidak segar atau ada yang tumpah. Corrupted database file seperti "lemari es yang rusak" - data di dalamnya mungkin sudah tidak bisa diakses atau ada yang hilang. Removing database file seperti "membuang lemari es yang rusak" dan membeli yang baru. `dotnet ef database update` seperti "mengisi lemari es baru" dengan semua makanan yang diperlukan, sesuai dengan "daftar belanja" (migrations) yang sudah dibuat.

**Langkah 29: Jika Database Error**
- Hapus file app.db jika ada
- Jalankan: `dotnet ef database update`

====================================================================================================

**TUJUAN:** Jika port yang digunakan sudah terpakai oleh aplikasi lain, langkah ini akan membantu mengatasi konflik port.

**TEORI DASAR:** Port conflicts terjadi ketika multiple applications mencoba menggunakan same network port. Port adalah logical endpoint dalam network communication yang diidentifikasi oleh number (0-65535). Well-known ports (0-1023) digunakan oleh system services, sedangkan dynamic ports (1024-65535) tersedia untuk user applications. Port binding memungkinkan application listen pada specific port untuk incoming connections. Port conflicts dapat di-resolve dengan changing port configuration, stopping conflicting applications, atau using different ports for different services.

**PENJELASAN UNTUK PEMULA:** Port conflicts seperti "dua restoran yang mencoba menggunakan alamat yang sama". Bayangkan ada dua restoran yang ingin buka di alamat yang sama - pasti akan ada konflik! Port seperti "alamat" untuk aplikasi di internet. Well-known ports seperti "alamat VIP" yang sudah direservasi untuk layanan tertentu (seperti port 80 untuk website). Dynamic ports seperti "alamat biasa" yang bisa digunakan siapa saja. Port binding seperti "mendaftarkan alamat" - memberitahu sistem: "Aplikasi saya akan buka di alamat ini". Port conflicts dapat diatasi dengan "pindah alamat" atau "menutup restoran lain" yang menggunakan alamat yang sama.

**Langkah 30: Jika Port Sudah Digunakan**
- Ganti port di Properties/launchSettings.json
- Atau matikan aplikasi lain yang menggunakan port yang sama

### Finalisasi

**TUJUAN:** Verifikasi sistem memastikan semua komponen aplikasi berfungsi dengan baik dan siap digunakan untuk produksi.

**TEORI DASAR:** System verification adalah final validation step yang memastikan semua components berfungsi correctly dan integrated properly. Verification checklist mencakup functional testing, performance validation, dan security assessment. Production readiness memerlukan confirmation bahwa semua features work as expected, error handling is robust, dan user experience is satisfactory. System verification membantu identify any remaining issues sebelum deployment ke production environment. Successful verification memberikan confidence bahwa application meets requirements dan dapat handle real-world usage scenarios.

**PENJELASAN UNTUK PEMULA:** System verification seperti "inspeksi akhir" sebelum rumah siap ditinggali. Bayangkan Anda sudah selesai membangun rumah - sebelum keluarga pindah, Anda harus "inspeksi" apakah semua sudah benar: lampu menyala, keran mengalir, pintu bisa dibuka/tutup, dan tidak ada yang bocor. Verification checklist seperti "daftar pemeriksaan" yang harus dipenuhi: ✅ semua fitur berfungsi, ✅ tidak ada error, ✅ tampilan bagus, ✅ database bekerja. Production readiness seperti "sertifikat layak huni" - memastikan rumah aman dan nyaman untuk ditinggali. Setelah semua checklist terpenuhi, aplikasi Anda siap digunakan oleh orang lain!

**Langkah 31: Verifikasi Sistem**
- Pastikan semua fitur berfungsi:
  - ✅ Halaman Home
  - ✅ Halaman Products
  - ✅ Tambah Produk
  - ✅ Edit Produk
  - ✅ Hapus Produk
  - ✅ Database SQLite
- Sistem CRUD Blazor Anda sudah siap digunakan!

---

## Catatan Penting:
- Pastikan selalu terhubung ke internet saat download package
- Jika ada error, baca pesan error dengan teliti
- Jangan ragu untuk restart Visual Studio Code jika ada masalah
- Backup project Anda secara berkala

## Selamat! 🎉
Anda telah berhasil membuat sistem CRUD Blazor yang lengkap dari nol, bahkan tanpa pengalaman programming sebelumnya!
