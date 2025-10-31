# Speech to Text - Konuşmayı Yazıya Çevirme Uygulaması

Bu proje, **Azure Speech Service** kullanarak konuşmayı yazıya çeviren basit bir C# Windows Forms uygulamasıdır.

## 📋 Proje Özellikleri

- ✅ **Azure Speech Service** API kullanımı (Profesyonel ve güvenilir)
- ✅ **Türkçe dil desteği** (Mükemmel tanıma oranı)
- ✅ **Online çalışma** (İnternet bağlantısı gerekir)
- ✅ Basit ve kullanıcı dostu arayüz
- ✅ Metni dosyaya kaydetme
- ✅ Hata yönetimi (try-catch blokları)
- ✅ Açıklamalı kod yapısı

## 🎯 Form Elemanları

1. **Başlat Butonu**: Konuşma tanımayı başlatır
2. **Durdur Butonu**: Konuşma tanımayı durdurur
3. **Metin Kutusu**: Tanınan metinlerin yazdırıldığı alan (çok satırlı)
4. **Kaydet Butonu**: Metni .txt dosyasına kaydeder
5. **Temizle Butonu**: Metin kutusunu temizler
6. **Durum Etiketi**: Uygulamanın mevcut durumunu gösterir

## 🚀 Çalıştırma Adımları

### Gereksinimler
- .NET 8.0 SDK veya üzeri
- Visual Studio 2022 (önerilen) veya Visual Studio Code
- Windows 10/11 işletim sistemi
- Mikrofon cihazı
- **Azure Speech Service API Key** (Ücretsiz hesaplarda aylık 5 saat ücretsiz)
- İnternet bağlantısı

### Adım 1: Azure Speech Service API Key Alma

1. **Azure Portal**'a gidin: https://portal.azure.com
2. Hesabınız yoksa ücretsiz hesap oluşturun (12 ay ücretsiz kredi)
3. **"Kaynak Oluştur"** (Create a Resource) butonuna tıklayın
4. Arama kutusuna **"Speech"** yazın ve **"Speech"** servisini seçin
5. **"Oluştur"** (Create) butonuna tıklayın
6. Formu doldurun:
   - **Abonelik**: Ücretsiz ücretsiz hesap seçin
   - **Kaynak Grubu**: Yeni oluşturun veya mevcut seçin
   - **Bölge**: `West US` veya size yakın bir bölge seçin
   - **Fiyatlandırma Katmanı**: **F0 (Ücretsiz)** - Aylık 5 saat ücretsiz
   - **İsim**: İstediğiniz bir isim (örn: SpeechToText)
7. **"Gözden Geçir ve Oluştur"** (Review + Create) butonuna tıklayın
8. Oluşturduktan sonra, oluşturduğunuz kaynağa gidin
9. **"Anahtarlar ve Uç Nokta"** (Keys and Endpoint) bölümüne gidin
10. **KEY 1** değerini kopyalayın (API Key)
11. **Location/Region** değerini kopyalayın (örn: westus)

### Adım 2: Visual Studio'da Projeyi Açma

1. Visual Studio 2022'yi açın
2. **File > Open > Project/Solution** menüsüne gidin
3. `SpeechToText.csproj` dosyasını seçin ve açın

### Adım 3: Bağımlılıkları Yükleme

1. Proje otomatik olarak restore edilecektir
2. Eğer sorun olursa, **Solution Explorer**'da projeye sağ tıklayın
3. **Restore NuGet Packages** seçeneğine tıklayın

### Adım 4: Projeyi Derleme

1. **Build > Build Solution** menüsüne tıklayın (veya **Ctrl+Shift+B** tuşlarına basın)
2. Derleme başarıyla tamamlanmalı

### Adım 5: API Key ve Region'u Koda Yazma (Opsiyonel)

**Form1.cs** dosyasını açın ve 58-59. satırlara API Key ve Region'u yazın:

```csharp
string apiKey = "BURAYA_API_KEY_YAZIN";  // Azure'dan aldığınız KEY 1
string region = "BURAYA_REGION_YAZIN";    // Örnek: westus, eastus
```

**NOT**: Eğer koda yazmazsanız, uygulama her açıldığında sizden sorar.

### Adım 6: Uygulamayı Çalıştırma

1. **Debug > Start Debugging** menüsüne tıklayın (veya **F5** tuşuna basın)
2. API Key koda yazıldıysa direkt açılır
3. Yazılmadıysa açılan formda **API Key** ve **Region** bilgilerini girin

### Adım 7: Mikrofon İzni

1. İlk çalıştırmada Windows mikrofon erişimi isteyebilir
2. **"Allow"** butonuna tıklayarak izin verin

### Adım 8: Kullanım

1. **Başlat** butonuna tıklayın
2. Mikrofona Türkçe konuşun
3. Konuşmanız metin kutusuna yazılacaktır
4. İstediğiniz zaman **Durdur** butonuna tıklayın
5. Metni kaydetmek için **Kaydet** butonuna tıklayın
6. Metni temizlemek için **Temizle** butonuna tıklayın

## 📁 Proje Dosya Yapısı

```
SpeechToText/
├── Form1.cs              # Ana form mantık kodu (Azure Speech Service entegrasyonu)
├── Form1.Designer.cs     # Form tasarım dosyası (UI elemanlarının tanımlamaları)
├── Program.cs            # Ana giriş noktası
├── SpeechToText.csproj   # Proje dosyası (.NET 8.0)
└── README.md             # Bu dosya
```

## 💻 Kod Açıklamaları

### Ana Metodlar

- **InitializeSpeechRecognition()**: Azure Speech Service yapılandırmasını başlatır
- **ShowApiKeyDialog()**: Kullanıcıdan API Key ve Region bilgilerini alır
- **Recognizer_Recognized()**: Konuşma tanındığında tetiklenir, metni TextBox'a ekler
- **buttonStart_Click()**: Konuşma tanımayı başlatır
- **buttonStop_Click()**: Konuşma tanımayı durdurur
- **buttonSave_Click()**: Metni .txt dosyasına kaydeder
- **OnFormClosing()**: Form kapatılırken kaynakları temizler

### Teknolojiler

- **Azure Speech Service**: Microsoft'un profesyonel konuşma tanıma servisi
- **Microsoft.CognitiveServices.Speech**: Azure Speech SDK NuGet paketi
- **Windows Forms**: Grafik kullanıcı arayüzü
- **.NET 8.0**: Framework versiyonu

### Azure Speech Service Avantajları

- ✅ Türkçe için mükemmel tanıma oranı
- ✅ Yüksek doğruluk
- ✅ Güvenilir servis (Microsoft altyapısı)
- ✅ Ücretsiz tier: Aylık 5 saat
- ✅ Ölçeklenebilir
- ✅ Profesyonel kullanım

## ⚠️ Dikkat Edilmesi Gerekenler

1. Mikrofonun düzgün bağlı olduğundan emin olun
2. Windows'un mikrofon erişim iznini verdiğinden emin olun
3. **İnternet bağlantısı gereklidir** (Azure Speech Service online çalışır)
4. API Key'i güvenli tutun, başkalarıyla paylaşmayın
5. Azure ücretsiz tier'da kullanım limiti aşılırsa ücret alınabilir

## 💰 Maliyet Bilgileri

- **F0 Tier (Ücretsiz)**: Aylık 5 saat ücretsiz
- **S0 Tier**: Saatlik $1 (yaklaşık)
- Detaylı fiyatlandırma: https://azure.microsoft.com/pricing/details/cognitive-services/speech-services/

## 🔧 Sorun Giderme

### Problem: "API Key boş olamaz" hatası
**Çözüm**: 
- Azure Portal'dan doğru API Key'i kopyaladığınızdan emin olun
- Boşluk olmadan tam olarak yapıştırın

### Problem: "AuthenticationFailure" veya "401 Authentication error" hatası
**Çözüm**:
- API Key'in doğru olduğundan emin olun
- Region'ın API Key'le aynı bölgede olduğundan emin olun
- API Key'i Azure Portal'dan tekrar kopyalayın
- Boşluk olmadan tam olarak yapıştırın
- Speech Service kaynağınızın aktif olduğundan emin olun

### Problem: Mikrofon çalışmıyor
**Çözüm**:
- Windows Settings > Privacy > Microphone bölümünden erişim iznini kontrol edin
- Mikrofonun ses seviyesini ayarlayın

### Problem: "Insufficient speech" hatası
**Çözüm**:
- Daha yüksek sesle konuşun
- Mikrofona daha yakın olun
- Arka plan gürültüsünü azaltın

### Problem: Derleme hatası
**Çözüm**:
- .NET 8.0 SDK'nın kurulu olduğundan emin olun
- Visual Studio'yu güncelleyin
- Projeyi temizleyip yeniden derleyin (Build > Clean Solution, sonra Build > Build Solution)

## 📝 Lisans

Bu proje öğrenme amaçlı geliştirilmiştir.

## 👨‍💻 Notlar

**Bu proje Visual Studio'da sorunsuz çalışır.**

### Azure Speech Service vs Windows Speech Recognition

**Azure Speech Service Kullanma Nedenleri:**
- ✅ Türkçe için mükemmel tanıma (Windows Speech Recognition Türkçe gerektirir)
- ✅ Profesyonel ve güvenilir
- ✅ Yüksek doğruluk
- ✅ Hizmet kesintisi yok
- ✅ Sürekli güncellenen modeller

**Windows Speech Recognition Değiştirme Nedeni:**
- ❌ Türkçe dil paketi kurulu olmayabilir
- ❌ Sistem bağımlılığı
- ❌ Daha düşük tanıma oranı
- ❌ Kurulum gerektirir
