# Snake Game

Visual Basic / Windows Forms ile yazılmış yılan oyunu. Davranışlar
[Snake_Game_Test_Cases.docx](Snake_Game_Test_Cases.docx) belgesindeki dokuz senaryoyu esas alır.

## Tek tıkla çalıştırma

1. GitHub'da **Code → Download ZIP** ile projeyi indirin ve ZIP'i bir klasöre çıkarın.
2. **BASLAT.cmd** dosyasına çift tıklayın.

Başlatıcı kaynak kodu derler ve oyunu açar. Visual Studio, .NET SDK veya NuGet
paketi kurulumu gerekmez. Windows 10/11 ve .NET Framework 4.8 gerekir.
Derlenen uygulama `dist/Snake_Game.exe` konumundadır.

## Oynanış

- **W:** yukarı, **A:** sola, **S:** aşağı, **D:** sağa (büyük harfler de desteklenir).
- Oyun ilk yön tuşuna basıldığında hareket eder; başlangıçta tek beyaz 10×10 segment vardır.
- Kırmızı 10×10 yemi yiyince yılan bir segment uzar ve yem alan içinde yeniden konumlanır.
- Duvara veya gövdenin herhangi bir segmentine çarpınca hareket durur ve **You Lost** mesajı gösterilir.
- Yeni oyun için pencereyi kapatıp `BASLAT.cmd` dosyasını yeniden açın.

## Geliştirme ve test

Visual Studio ile `Snake_Game.sln` açılabilir (.NET Framework 4.8 targeting pack gerekir).
Visual Studio olmadan derleme:

```powershell
powershell.exe -NoProfile -ExecutionPolicy Bypass -File .\scripts\build.ps1
```

Belgedeki testlerin otomatik karşılıkları:

```powershell
powershell.exe -NoProfile -ExecutionPolicy Bypass -File .\scripts\test.ps1
```

Orijinal test raporu geçmiş bulguları içerir; düzeltilen davranışlar ve güncel
doğrulama sonuçları [TEST_RESULTS.md](TEST_RESULTS.md) dosyasında açıklanır.
