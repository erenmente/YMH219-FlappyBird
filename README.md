# YMH219 – Flappy Bird (Windows Forms)

Nesne Tabanlı Programlama (YMH 219) dersi ek uygulama ödevi.

Windows Forms üzerinde **Timer** ile oyun döngüsü ve **klavye olayları** kullanılarak geliştirilmiş
Flappy Bird benzeri bir masaüstü oyunu. Amaç; görsel nesnelerin çalışma zamanında hareket ettirilmesi,
çarpışma kontrolü ve oyun durumunun nesne tabanlı bir yapıyla (kalıtım, soyut sınıf, olaylar) yönetilmesidir.

## Kullanılan Teknolojiler

| Teknoloji | Açıklama |
|-----------|----------|
| C# / .NET 8 (`net8.0-windows`) | Uygulama dili ve çalışma ortamı |
| Windows Forms | Pencere, Timer, klavye/fare olayları |
| GDI+ (`System.Drawing`) | Kuş, boru, zemin ve yazıların çizimi |
| `System.IO.File` | En yüksek skorun dosyada saklanması |

Harici NuGet paketi kullanılmamıştır. Tüm grafikler kodla çizilir (resim dosyası yoktur).

## Kurulum ve Çalıştırma

**Gereksinimler:** Windows 10/11, Visual Studio 2022 veya 2026 (".NET masaüstü geliştirme" iş yükü)
ya da .NET 8 (veya daha yeni) SDK.

**Visual Studio ile:**
1. Depoyu klonlayın: `git clone https://github.com/erenmente/YMH219-FlappyBird.git`
2. `YMH219-FlappyBird.sln` dosyasını Visual Studio ile açın.
3. `F5` ile derleyip çalıştırın.

**Komut satırı ile:**
```bash
git clone https://github.com/erenmente/YMH219-FlappyBird.git
cd YMH219-FlappyBird
dotnet run --project FlappyBird
```

## Kontroller

| Tuş / Eylem | İşlev |
|-------------|-------|
| `Space`, `↑` veya sol tık | Zıpla (ilk basışta oyun başlar) |
| `R` veya **Yeni Oyun** butonu | Oyunu yeniden başlat |

## Temel Özellikler

- Kuş klavye ile yukarı zıplar, **yer çekimi** etkisiyle aşağı düşer.
- **3 engel** (boru çifti) sağdan sola hareket eder; ekrandan çıkan engel yeni nesne oluşturulmadan
  rastgele bir boşlukla **yeniden konumlandırılır**.
- Kuş boruya veya zemine çarptığında Timer durur ve **Game Over** ekranı gösterilir.
- Her geçilen engel için **skor** 1 artar.
- **Yeni Oyun / R** ile oyun sıfırlanır.
- **Seviye sistemi:** her 5 puanda bir seviye atlanır ve engellerin hızı artar.
- **En yüksek skor** `%LOCALAPPDATA%\YMH219-FlappyBird\highscore.txt` dosyasında saklanır;
  rekor kırılınca "Yeni rekor!" yazısı çıkar.
- Çift tamponlu (double-buffered) çizim sayesinde ekran titremez.

## Sınıf Tasarımı

```
FlappyBird/
├── Program.cs
├── Controls/
│   └── GamePanel.cs        # Panel'den türetilmiş, DoubleBuffered oyun alanı
├── Forms/
│   ├── MainForm.cs         # Timer, klavye/fare olayları ve çizim
│   └── MainForm.Designer.cs
├── Models/
│   ├── GameObject.cs       # Soyut temel sınıf: konum, boyut, HitBox, abstract Draw()
│   ├── Bird.cs             # GameObject'ten türer: Flap(), ApplyGravity()
│   ├── Pipe.cs             # GameObject'ten türer: tek boru
│   ├── PipePair.cs         # Üst + alt boru = bir engel; hareket ve yeniden konumlandırma
│   ├── GameState.cs        # Ready / Running / GameOver
│   └── GameSettings.cs     # Yer çekimi, hız, boşluk vb. tüm ayarlar
└── Services/
    ├── GameEngine.cs       # Oyun kuralları: güncelleme, skor, seviye, çarpışma
    └── HighScoreService.cs # En yüksek skoru dosyaya yazma/okuma
```

- **Kalıtım ve polimorfizm:** `Bird` ve `Pipe`, soyut `GameObject` sınıfından türer ve `Draw()` metodunu
  kendine göre uygular. `Bird`, çarpışma alanını (`HitBox`) override ederek daraltır.
- **Kapsülleme:** Skor, hız, seviye ve durum `GameEngine` içinde `private set` özelliklerle tutulur;
  form bunları yalnızca okur.
- **Olaylar (event):** `GameEngine`, `ScoreChanged` ve `StateChanged` olaylarını tetikler; form bu
  olayları dinleyerek etiketleri günceller ve Timer'ı durdurur/başlatır.

## Ekran Görüntüleri

| Oyun sırasında | Game Over |
|----------------|-----------|
| ![Oyun sırasında](docs/screenshots/01-oyun.png) | ![Game Over](docs/screenshots/02-game-over.png) |

## Bilinen Sınırlamalar / Geliştirme Notları

- Ses efekti ve farklı zorluk seviyesi seçimi henüz yoktur.
- Oyun hızı Timer aralığına (20 ms) bağlıdır; çok yavaş bilgisayarlarda oyun biraz yavaşlayabilir.
- Tüm grafikler basit geometrik şekillerle çizilmiştir.

## Öğrenci Bilgileri

- **Ad Soyad:** Muhammet Eren Mente
- **Öğrenci No:** 250542026
- **Ders:** Nesne Tabanlı Programlama (YMH 219)
