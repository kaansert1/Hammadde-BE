# IIS'e Publish Etme Rehberi

## Adım 1: Release Build Alın
```powershell
cd "C:\Users\w10\Desktop\peksan hammade-yeni\PeksanDatBe-main\WebAPI"
dotnet publish --configuration Release --output ./publish
```

## Adım 2: IIS Site Klasörünü Bulun

### IIS Manager'dan:
1. IIS Manager'ı açın (inetmgr)
2. Sol taraftan "Sites" → Web sitenizi seçin
3. Sağ panelde "Basic Settings..." → "Physical Path" değerini not edin
   - Örnek: `C:\inetpub\wwwroot\WebAPI` veya `C:\PeksanAPI`

### Alternatif (PowerShell):
```powershell
Import-Module WebAdministration
Get-Website | Select-Object Name, PhysicalPath
```

## Adım 3: Dosyaları Kopyalayın

### ÖNEMLİ: Önce yedek alın!
```powershell
# IIS klasörünü yedekleyin
$iisPath = "C:\inetpub\wwwroot\WebAPI"  # IIS klasörünüzü yazın
$backupPath = "C:\Backup\WebAPI_$(Get-Date -Format 'yyyyMMdd_HHmmss')"
Copy-Item -Path $iisPath -Destination $backupPath -Recurse
```

### Dosyaları kopyalayın:
```powershell
# Publish klasöründen IIS klasörüne kopyala
$publishPath = "C:\Users\w10\Desktop\peksan hammade-yeni\PeksanDatBe-main\WebAPI\publish"
$iisPath = "C:\inetpub\wwwroot\WebAPI"  # IIS klasörünüzü yazın

# ÖNEMLİ: IIS Application Pool'u durdurun
Stop-WebAppPool -Name "YourAppPoolName"  # App Pool adınızı yazın

# Dosyaları kopyala
Copy-Item -Path "$publishPath\*" -Destination $iisPath -Recurse -Force

# appsettings dosyalarının kopyalandığını doğrula
Get-ChildItem "$iisPath\appsettings*.json" | Select-Object Name

# IIS Application Pool'u başlatın
Start-WebAppPool -Name "YourAppPoolName"
```

## Adım 4: appsettings Dosyalarını Kontrol Edin

IIS klasöründe şu dosyaların olması gerekiyor:
- ✅ `appsettings.json`
- ✅ `appsettings.Development.json`
- ✅ `appsettings.Staging.json`
- ✅ `appsettings.Production.json`
- ✅ `WebAPI.dll`
- ✅ `web.config`

## Adım 5: IIS Application Pool'u Yeniden Başlatın

### IIS Manager'dan:
1. IIS Manager → Application Pools
2. Web sitenizin Application Pool'unu bulun
3. Sağ tıklayın → "Recycle" veya "Stop" → "Start"

### PowerShell'den:
```powershell
Import-Module WebAdministration
Restart-WebAppPool -Name "YourAppPoolName"
```

## Adım 6: Test Edin

Tarayıcıda veya PowerShell'de:
```powershell
$response = Invoke-RestMethod -Uri "http://192.168.2.251:7777/api/rawMaterial/barrels"
$response.rawMaterial | Select-String -Pattern "130|135|140|145"
```

---

## Yöntem 2: Visual Studio ile Publish

1. Visual Studio'da projeyi açın
2. Solution Explorer'da WebAPI projesine sağ tıklayın
3. "Publish" seçeneğini seçin
4. "New" → "Folder" seçin
5. IIS klasör yolunu yazın: `C:\inetpub\wwwroot\WebAPI`
6. "Finish" → "Publish" butonuna tıklayın

---

## Yöntem 3: Web Deploy ile (Uzak Sunucu İçin)

```powershell
dotnet publish --configuration Release --output ./publish
msdeploy.exe -verb:sync -source:package='./publish.zip' -dest:auto,ComputerName='http://192.168.2.251:8172/msdeploy.axd',UserName='username',Password='password'
```

---

## Sorun Giderme

### Hata: "File is in use"
```powershell
# Application Pool'u durdurun
Stop-WebAppPool -Name "YourAppPoolName"
# Kopyalayın
# Sonra başlatın
Start-WebAppPool -Name "YourAppPoolName"
```

### Hata: "Access Denied"
- IIS_IUSRS kullanıcısına klasör için yazma yetkisi verin
- Veya Administrator olarak çalıştırın

### appsettings Dosyaları Güncellenmiyor
- IIS klasöründeki dosyaları manuel olarak kontrol edin
- Application Pool'u tamamen durdurup başlatın
- Sunucuyu yeniden başlatın (son çare)

