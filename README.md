# Elektrikli Araç Batarya Değiştirme VR Simülasyonu

## Proje Hakkında

Bu proje, elektrikli araçların batarya değiştirme işlemlerini sanal gerçeklik (VR) ortamında simüle etmek amacıyla geliştirilmiştir.

Kullanıcı, VR ortamında elektrikli aracın bataryasına müdahale edebilir, batarya durumlarını inceleyebilir ve batarya değiştirme işlemlerini deneyimleyebilir.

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

Projeyi çalıştırmak için aşağıdaki programların kurulması gerekmektedir:

- Unity Hub
- Unity Editor 6000.5.2f1
- Git
- Visual Studio veya JetBrains Rider (C# geliştirme için)

### 2. Unity Sürümünün Kurulması

1. Unity Hub uygulamasını açın.
2. Installs bölümüne girin.
3. Install Editor seçeneğine tıklayın.
4. Unity 6000.5.2f1 sürümünü kurun.
5. Gerekli geliştirme modüllerini hedef platformunuza göre seçin.

### 3. Projenin İndirilmesi

Terminal veya Git Bash üzerinden:

```bash
git clone REPOSITORY_URL
```

`REPOSITORY_URL` yerine GitHub deposunun bağlantısını yazın.

Alternatif olarak GitHub üzerinden Code → Download ZIP seçeneğiyle projeyi indirebilirsiniz.

### 4. Projenin Unity'de Açılması

1. Unity Hub uygulamasını açın.
2. Projects bölümüne girin.
3. Add → Add project from disk seçeneğini kullanın.
4. İndirdiğiniz `SanalGerceklikProje` klasörünü seçin.
5. Projeyi Unity 6000.5.2f1 sürümüyle açın.
6. Unity'nin gerekli paketleri yüklemesini ve import işlemlerini tamamlamasını bekleyin.

**Not:** Projede kullanılan paketler `Packages/manifest.json` dosyasında tanımlıdır. Unity, paketleri Package Manager üzerinden otomatik olarak çözümlemeye çalışır. İlk açılışta internet bağlantısı gerekebilir.

## Proje Sahne Yapısı

Projede bulunan sahneler:

- Sahne 1
- Sahne 2
- Sahne 3

Sahneler Unity içerisindeki Build Profiles bölümünden kontrol edilebilir.

## VR Kullanımı

Proje, XR Interaction Toolkit ve OpenXR altyapısını kullanmaktadır.

VR cihazıyla çalıştırmak için:

1. Hedef VR cihazının bağlantısını hazırlayın.
2. Unity XR Plug-in Management ayarlarını kontrol edin.
3. OpenXR yapılandırmasının hedef cihazla uyumlu olduğundan emin olun.
4. Projeyi hedef platforma göre çalıştırın veya build alın.

## Önemli Dosyalar

- `Assets/`: Projenin sahneleri, scriptleri, modelleri ve diğer varlıkları.
- `Packages/manifest.json`: Projede kullanılan Unity paketleri.
- `ProjectSettings/`: Unity proje ayarları.
- `ProjectSettings/EditorBuildSettings.asset`: Build işleminde kullanılan sahneler.

## Dikkat Edilmesi Gerekenler

- Projeyi mümkün olduğunca Unity 6000.5.2f1 sürümüyle açın.
- İlk açılışta paketlerin yüklenmesini bekleyin.
- Proje dosyalarını taşırken `Assets`, `Packages` ve `ProjectSettings` klasörlerini koruyun.
- Çalışma sırasında oluşturulan `Library` klasörü Unity tarafından otomatik oluşturulur.

## Geliştirici Ekibi

Elektrikli Araç Batarya Değiştirme VR Simülasyonu Projesi
