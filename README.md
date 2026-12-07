# Elektrikli Araç Batarya Değiştirme VR Simülasyonu

## Proje Hakkında

Bu proje, Kocaeli Üniversitesi Teknoloji Fakültesi Bilişim Sistemleri Mühendisliği Bölümü kapsamında, **Sanal Gerçeklik (VR) dersi** için geliştirilmiştir.

Projenin amacı, elektrikli araçların batarya değiştirme işlemlerini sanal gerçeklik ortamında simüle ederek kullanıcıya etkileşimli ve uygulamalı bir deneyim sunmaktır.

Simülasyon kapsamında kullanıcıların VR ortamında nesnelerle fiziksel etkileşim kurması, batarya değiştirme süreçlerini deneyimlemesi ve batarya durumlarını incelemesi hedeflenmektedir.

Proje geliştirme sürecinde aşağıdaki VR konuları üzerinde çalışılmıştır:

- **VR'da Hareket ve Navigasyon:** Teleportation, Continuous Movement ve Snap Turn.
- **Fiziksel Etkileşim:** Physics, Collision ve nesnelerin fiziksel davranışları.
- **Nesne Etkileşimi:** Grabbing mekanizması ile nesneleri tutma, taşıma ve yerleştirme.
- **VR Ortamı:** Etkileşimli sanal ortam ve kullanıcı deneyimi tasarımı.
- **Batarya Simülasyonu:** Elektrikli araç bataryalarının durumlarının incelenmesi ve batarya değiştirme senaryoları.

## Geliştirici Ekip

Bu proje, Kocaeli Üniversitesi Teknoloji Fakültesi Bilişim Sistemleri Mühendisliği öğrencileri tarafından, Sanal Gerçeklik dersi kapsamında ortaklaşa geliştirilmiştir.

| Geliştirici | GitHub |
|---|---|
| İlyas Can Yarımkol | [@icanKuleli61](https://github.com/icanKuleli61) |
| Turkay Jafarli | [@jafarliturkay](https://github.com/jafarliturkay) |

## Kullanılan Teknolojiler

- Unity 6000.5.2f1
- C#
- XR Interaction Toolkit 3.5.1
- OpenXR 1.17.1
- XR Plug-in Management 4.6.0
- Input System 1.19.0
- Universal Render Pipeline (URP) 17.5.0
- AI Navigation 2.0.13
- glTFast

## Geliştirme Ortamının Kurulumu

### 1. Gerekli Programlar

- Unity Hub
- Unity Editor 6000.5.2f1
- Git
- Visual Studio veya JetBrains Rider

### 2. Unity Sürümünün Kurulması

1. Unity Hub uygulamasını açın.
2. Installs bölümüne girin.
3. Install Editor seçeneğine tıklayın.
4. Unity 6000.5.2f1 sürümünü kurun.
5. Hedef platformunuza uygun geliştirme modüllerini seçin.

### 3. Projenin İndirilmesi

Git Bash veya terminal üzerinden:

```bash
git clone REPOSITORY_URL
```

`REPOSITORY_URL` yerine projenin GitHub depo bağlantısını yazın.

### 4. Projenin Unity'de Açılması

1. Unity Hub uygulamasını açın.
2. Projects bölümüne girin.
3. Add → Add project from disk seçeneğine tıklayın.
4. İndirilen `SanalGerceklikProje` klasörünü seçin.
5. Projeyi Unity 6000.5.2f1 sürümüyle açın.
6. Gerekli paketlerin yüklenmesini ve Asset Import işleminin tamamlanmasını bekleyin.

### 5. Kullanılan Paketler

Projede kullanılan Unity paketleri `Packages/manifest.json` dosyasında tanımlanmıştır. Unity, bu paketleri proje açılışında otomatik olarak yüklemeye çalışır.

## Proje Sahne Yapısı

Projede bulunan sahneler:

- Sahne 1
- Sahne 2
- Sahne 3

Sahneler Unity içerisindeki Build Profiles bölümünden kontrol edilebilir.

## VR Kullanımı

Proje, XR Interaction Toolkit ve OpenXR altyapısını kullanmaktadır.

VR cihazında çalıştırmak için:

1. VR cihazının bağlantısını hazırlayın.
2. XR Plug-in Management ayarlarını kontrol edin.
3. OpenXR yapılandırmasını hedef cihaza uygun şekilde ayarlayın.
4. Projeyi hedef platform için çalıştırın veya build alın.

## Önemli Proje Klasörleri

- `Assets/`: Sahneler, C# scriptleri, modeller ve diğer proje varlıkları.
- `Packages/`: Kullanılan Unity paketlerinin tanımları.
- `ProjectSettings/`: Unity proje ayarları.
- `ProjectSettings/EditorBuildSettings.asset`: Build işleminde kullanılacak sahneler.

## Notlar

- Projenin Unity 6000.5.2f1 sürümüyle açılması önerilir.
- İlk açılışta paketlerin yüklenmesi için internet bağlantısı gerekebilir.
- `Library` klasörü Unity tarafından otomatik oluşturulur.
- Proje dosyalarını başka bir bilgisayara taşırken `Assets`, `Packages` ve `ProjectSettings` klasörleri korunmalıdır.
