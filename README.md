# MedMapTr Yönetim Paneli

MedMapTr sisteminin yönetim paneli. Hastaneler, departmanlar ve doluluk bilgileri
gibi verileri yönetmek için ASP.NET Core MVC uygulaması.

## Gereksinimler

- .NET SDK `net10.0`
- Çalışan MedMapTr backend API'si

## Kurulum

1) Backend adresini yapılandırın:

- `appsettings.json` içindeki `Backend:BaseUrl` alanını güncelleyin veya
- `BACKEND_BASE_URL` ortam değişkenini ayarlayın

2) Uygulamayı çalıştırın:

```powershell
dotnet run
```

## Yapılandırma

- `Backend:BaseUrl`: Backend API temel adresi
- `BACKEND_BASE_URL`: `Backend:BaseUrl` değeri için alternatif ortam değişkeni

Örnek:

```powershell
$env:BACKEND_BASE_URL="http://localhost:5066"
dotnet run
```

## Geliştirme

- Varsayılan rota: `/{controller=Dashboard}/{action=Index}/{id?}`
- Statik dosyalar: `wwwroot/`

## Lisans

Belirtilmemiş.
