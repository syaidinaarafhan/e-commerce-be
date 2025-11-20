# TestAW - E-Commerce Backend API

Backend API untuk website e-commerce sederhana dengan integrasi Midtrans Snap Payment Gateway. Dibangun menggunakan ASP.NET Core 9 dengan pola clean architecture.

## 📋 Overview

Proyek ini adalah solusi untuk test programmer yang mengharuskan membuat e-commerce dengan fitur:
- Manajemen produk dan keranjang
- Checkout dengan integrasi Midtrans Snap
- Webhook notifikasi pembayaran
- Riwayat transaksi

## 🛠 Tech Stack

- **.NET 9**
- **Entity Framework Core** (ORM)
- **SQL Server** (Database)
- **System.Net.Http.HttpClient** (Midtrans Integration)
- **Cookie Authentication**

## 📦 Prerequisites

- .NET 9 SDK
- SQL Server (lokal atau cloud)
- Akun Midtrans (Sandbox Mode) - https://dashboard.sandbox.midtrans.com

## 🚀 Setup

### 1. Clone & Install Dependencies
```bash
git clone <your-repo-url>
cd TestAW
dotnet restore
```

### 2. Konfigurasi Midtrans
- Buka https://dashboard.sandbox.midtrans.com
- Dapatkan **Server Key** dan **Client Key**
- Update di `appsettings.json`:
```json
"Midtrans": {
  "ServerKey": "your-server-key",
  "ClientKey": "your-client-key",
  "IsProduction": false
}
```

### 3. Konfigurasi Database
Edit `appsettings.json` - ubah `DefaultConnection`:
```json
"ConnectionStrings": {
  "DefaultConnection": "Server=localhost;User=sa;Password=YourPassword;Database=TestAWDb"
}
```

### 4. Migration & Database
```bash
dotnet ef migrations add InitialCreate
dotnet ef database update
```

### 5. Run Aplikasi
```bash
dotnet run
```
API berjalan di `http://localhost:5000`

## ⚙️ Konfigurasi Environment

**`appsettings.json`** - Production config
```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Server=localhost;User=;Password=;Database=yourdbname"
  },
  "Midtrans": {
    "ServerKey": "key",
    "ClientKey": "key",
    "IsProduction": false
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

**`appsettings.Development.json`** - Development config (jangan push)
```json
{
  "Logging": {
    "LogLevel": {
      "Default": "Debug"
    }
  }
}
```

## 📁 Struktur Folder

```
Models/          - Entity: CartModel, OrderModel, ProductModel, MidtransNotification
Controllers/     - Endpoints: AuthController, ProductController, OrderController, PaymentController
Services/        - Business Logic: AuthService, MidtransService, OrderService, ProductService
DTO/             - Data transfer objects
Migrations/      - Database migrations
db/              - SQL scripts
```

## 🔌 API Endpoints

### Auth (Cookie-based)
- `POST /api/auth/login` - Login pengguna
- `POST /api/auth/register` - Register akun baru
- `POST /api/auth/logout` - Logout

### Product
- `GET /api/products` - Daftar semua produk
- `GET /api/products/{id}` - Detail produk

### Order & Cart
- `POST /api/orders/add-to-cart` - Tambah produk ke keranjang
- `GET /api/orders/cart` - Lihat keranjang
- `POST /api/orders/checkout` - Checkout
- `GET /api/orders/history` - Riwayat transaksi

### Payment (Midtrans Integration)
- `POST /api/payment/token` - Generate Snap Token (gunakan HttpClient ke Midtrans API)
- `POST /api/payment/notification` - Webhook untuk notifikasi pembayaran dari Midtrans

## 🔐 Authentication

Menggunakan **Cookie Authentication**:
- Cookie di-generate setelah login berhasil
- Setiap request authenticated memerlukan valid cookie
- Logout menghapus cookie

## 💳 Midtrans Integration

### Generate Snap Token (HttpClient)
```csharp
// Dalam MidtransService.cs
using System.Net.Http;

var request = new HttpRequestMessage(HttpMethod.Post, "https://app.sandbox.midtrans.com/snap/v1/transactions");
request.Headers.Add("Authorization", $"Basic {Base64Encode(ServerKey)}");
request.Content = new StringContent(JsonConvert.SerializeObject(payload), Encoding.UTF8, "application/json");

var response = await _httpClient.SendAsync(request);
```

### Webhook Notification (Ngrok)

Untuk menerima notifikasi status pembayaran dari Midtrans saat development:

1. **Setup Ngrok**
   ```bash
   ngrok http 5121
   ```
   Akan generate URL publik: `https://xxxx-xxxx-xxxx.ngrok.io`

2. **Set Webhook di Midtrans Dashboard**
   - Buka https://dashboard.sandbox.midtrans.com
   - Settings → Notification URL
   - Isi: `https://xxxx-xxxx-xxxx.ngrok.io/api/payment/notification`

3. **Endpoint Webhook**
   - POST `/api/payment/notification` menerima notifikasi dari Midtrans
   - Update status transaksi di database (success/pending/failed)

## 🧪 Testing

```bash
# Build
dotnet build

# Run
dotnet run

# Watch mode (auto-restart)
dotnet watch run
```

## 📚 Referensi

- [Midtrans Documentation](https://docs.midtrans.com/)
- [ASP.NET Core Docs](https://docs.microsoft.com/en-us/aspnet/core/)
- [Entity Framework Core](https://docs.microsoft.com/en-us/ef/core/)

## ✅ Checklist Fitur

- [ ] Halaman Produk (list dari DB)
- [ ] Keranjang & Total Harga Otomatis
- [ ] Form Checkout (nama, email, alamat, HP)
- [ ] Integrasi Midtrans Snap Token (HttpClient)
- [ ] Webhook Notifikasi Pembayaran
- [ ] Status Transaksi (Success/Pending/Failed)
- [ ] Riwayat Transaksi
- [ ] Cookie Authentication
- [ ] Error Handling
- [ ] Clean Code & Dokumentasi
