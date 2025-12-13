# PeksanDatBe Backend (kısa rehber)

## Kurulum
- Gereksinim: .NET 7 SDK, SQL Server erişimi, Netsis bilgileri.
- `WebAPI/appsettings.Template.json` dosyasını kopyalayın ve `appsettings.{Environment}.json` adıyla gerçek bağlantı/Netsis/OneSignal bilgileriyle doldurun. Bu dosyaları git’e eklemeyin.
- Gerekirse `ASPNETCORE_ENVIRONMENT` değeri: `Development` / `Staging` / `Production`.

## Çalıştırma (lokal)
```bash
cd WebAPI
dotnet restore
dotnet run --launch-profile "Dev_Development"
```
(Profil adını ihtiyacınıza göre değiştirin.)

## Publish
```bash
cd WebAPI
dotnet publish -c Release -o ../publish
```
`publish` klasörünü IIS/servise kopyalayın; ortam değişkeni hangi appsettings dosyasının okunacağını belirler.

## Notlar
- `appsettings*.json`, `launchSettings.json` ve `publish/` git’te ignore edilir; sırları repoya koymayın.
- Barrels listesi, bağlantı stringleri ve Netsis ayarları ilgili appsettings dosyasında tutulur.***
# DevArchitecture

DevArchitecture Open Source Rapid Application Framework for .Net 5

For full documentation support [DevArchitecture](https://www.devarchitecture.net)

[DevArchitecture Visual Studio Extensions](https://marketplace.visualstudio.com/search?term=devarchitecture&target=VS&category=All%20categories&vsVersion=&sortBy=Relevance)

![](https://www.devarchitecture.net/assets/images/image1-ce8537e256c57d119ad5559b6217d4c9.png)

# Support the DevArchitecture 

If you liked DevArchitecture Open Source Rapid Application Framework for .Net 5? 

## Please give a star to this repository ⭐

# Build Project with Any Terminal

``> dotnet build``

``
Build succeeded.
0 Warning(s)
0 Error(s)
``

# Run Api Project with Any Terminal

``> dotnet run -p WebAPI``
