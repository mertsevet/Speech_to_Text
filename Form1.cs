// Form1.cs - Ana form sınıfı
// Azure Speech Service ile konuşmayı yazıya çeviren form

using System;
using System.Collections.Generic;
using System.Drawing;
using System.IO;
using System.Windows.Forms;
using Microsoft.CognitiveServices.Speech;
using Microsoft.CognitiveServices.Speech.Audio;

namespace SpeechToText
{
    /// <summary>
    /// Ana form sınıfı
    /// Azure Speech Service API kullanarak konuşmayı metne çevirir
    /// </summary>
    public partial class Form1 : Form
    {
        // Azure Speech Service için yapılandırma
        private SpeechConfig? speechConfig;
        private SpeechRecognizer? recognizer;
        private AudioConfig? audioConfig;
        private bool isRecording = false;

        // Tanınan metinleri saklamak için liste
        private List<string> recognizedTextList;

        /// <summary>
        /// Form oluşturucu
        /// Bileşenleri ve olay yönlendiricileri başlatır
        /// </summary>
        public Form1()
        {
            InitializeComponent();
            recognizedTextList = new List<string>();
        }

        /// <summary>
        /// Form yüklendiğinde çalışır
        /// Azure Speech Service yapılandırmasını başlatır
        /// </summary>
        private void Form1_Load(object sender, EventArgs e)
        {
            InitializeSpeechRecognition();
        }

        /// <summary>
        /// Azure Speech Service yapılandırmasını başlatır
        /// Türkçe dil desteği ile çalışır
        /// </summary>
        private void InitializeSpeechRecognition()
        {
            try
            {
                // ========================== BURAYA GİRİN ==========================
                // Azure Portal'dan aldığınız API Key ve Region bilgilerini buraya yazın
                string apiKey = "ZR7NnvsFYTu7yQeM8eqhGQekBOcySKvG6P02EBm1FPNemAWDRLUqJQQJ99BJACYeBjFXJ3w3AAAYACOGpEDe";  // Azure Portal'dan API Key
                string region = "eastus";    // Örnek: westus, eastus, etc.
                // ==================================================================

                // Eğer API Key girilmemişse, dialog ile sor
                if (apiKey == "BURAYA_API_KEY_YAZIN" || string.IsNullOrWhiteSpace(apiKey))
                {
                    ShowApiKeyDialog();
                }
                else
                {
                    // API Key ve Region doğrudan koddan al
                    SetupAzureSpeech(apiKey, region);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ses tanıma başlatılamadı: " + ex.Message, 
                    "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
                labelStatus.Text = "Durum: Hata - " + ex.Message;
            }
        }

        /// <summary>
        /// Azure Speech Service'i verilen API Key ve Region ile yapılandırır
        /// </summary>
        private void SetupAzureSpeech(string apiKey, string region)
        {
            // Azure Speech Service yapılandırmasını oluştur
            speechConfig = SpeechConfig.FromSubscription(apiKey, region);
            speechConfig.SpeechRecognitionLanguage = "tr-TR"; // Türkçe

            // Ses girişi için yapılandırma
            audioConfig = AudioConfig.FromDefaultMicrophoneInput();

            // SpeechRecognizer oluştur
            recognizer = new SpeechRecognizer(speechConfig, audioConfig);

            // Event handler'ları bağla
            recognizer.Recognizing += Recognizer_Recognizing;
            recognizer.Recognized += Recognizer_Recognized;
            recognizer.Canceled += Recognizer_Canceled;
            recognizer.SessionStopped += Recognizer_SessionStopped;

            labelStatus.Text = "Durum: Hazır (Türkçe)";
        }

        /// <summary>
        /// Azure API key ve region bilgilerini kullanıcıdan ister
        /// </summary>
        private void ShowApiKeyDialog()
        {
            // API Key ve Region'ı almak için basit bir dialog
            string apiKey = "";
            string region = "";

            Form apiForm = new Form()
            {
                Text = "Azure Speech Service Ayarları",
                Width = 500,
                Height = 200,
                StartPosition = FormStartPosition.CenterParent,
                FormBorderStyle = FormBorderStyle.FixedDialog,
                MaximizeBox = false,
                MinimizeBox = false
            };

            Label lblKey = new Label() { 
                Text = "API Key:", 
                Left = 20, 
                Top = 20, 
                AutoSize = true 
            };
            TextBox txtKey = new TextBox() { 
                Left = 20, 
                Top = 45, 
                Width = 440,
                PasswordChar = '*'
            };

            Label lblRegion = new Label() { 
                Text = "Region (örn: westus):", 
                Left = 20, 
                Top = 80, 
                AutoSize = true 
            };
            TextBox txtRegion = new TextBox() { 
                Left = 20, 
                Top = 105, 
                Width = 440,
                Text = "westus"
            };

            Button btnOk = new Button() { 
                Text = "Tamam", 
                Left = 340, 
                Top = 140, 
                DialogResult = DialogResult.OK,
                Width = 60
            };
            Button btnCancel = new Button() { 
                Text = "İptal", 
                Left = 410, 
                Top = 140, 
                DialogResult = DialogResult.Cancel,
                Width = 50
            };

            apiForm.Controls.AddRange(new Control[] { lblKey, txtKey, lblRegion, txtRegion, btnOk, btnCancel });
            apiForm.AcceptButton = btnOk;
            apiForm.CancelButton = btnCancel;

            if (apiForm.ShowDialog() == DialogResult.OK)
            {
                apiKey = txtKey.Text.Trim();
                region = txtRegion.Text.Trim();

                if (string.IsNullOrEmpty(apiKey))
                {
                    MessageBox.Show("API Key boş olamaz!", "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    Application.Exit();
                    return;
                }

                if (string.IsNullOrEmpty(region))
                {
                    MessageBox.Show("Region boş olamaz!", "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    Application.Exit();
                    return;
                }

                // Azure Speech Service'i yapılandır
                SetupAzureSpeech(apiKey, region);
            }
            else
            {
                MessageBox.Show("API Key girilmedi. Uygulama kapatılıyor.", "Bilgi", 
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                Application.Exit();
            }
        }

        /// <summary>
        /// Konuşma tanınmaya devam ederken çalışır
        /// </summary>
        private void Recognizer_Recognizing(object sender, SpeechRecognitionEventArgs e)
        {
            if (textBoxResults.InvokeRequired)
            {
                textBoxResults.Invoke(new Action(() =>
                {
                    // Geçici metin gösterimi (opsiyonel)
                }));
            }
        }

        /// <summary>
        /// Konuşma başarıyla tanındığında çalışır
        /// Tanınan metni TextBox'a ekler
        /// </summary>
        private void Recognizer_Recognized(object sender, SpeechRecognitionEventArgs e)
        {
            if (e.Result.Reason == ResultReason.RecognizedSpeech)
            {
                string recognizedText = e.Result.Text;

                if (textBoxResults.InvokeRequired)
                {
                    textBoxResults.Invoke(new Action(() =>
                    {
                        textBoxResults.AppendText(recognizedText + " ");
                        recognizedTextList.Add(recognizedText);
                    }));
                }
                else
                {
                    textBoxResults.AppendText(recognizedText + " ");
                    recognizedTextList.Add(recognizedText);
                }
            }
        }

        /// <summary>
        /// Tanıma iptal edildiğinde çalışır
        /// </summary>
        private void Recognizer_Canceled(object sender, SpeechRecognitionCanceledEventArgs e)
        {
            if (e.Reason == CancellationReason.Error)
            {
                string errorMessage = $"Hata: {e.ErrorCode}\n\n";
                
                if (e.ErrorCode == CancellationErrorCode.ConnectionFailure || 
                    e.ErrorCode == CancellationErrorCode.AuthenticationFailure)
                {
                    errorMessage += "❌ API Key veya Region hatalı!\n\n" +
                                   "Kontrol Listesi:\n" +
                                   "1. Azure Portal'dan API Key'i doğru kopyaladınız mı?\n" +
                                   "2. Region'u doğru girdiniz mi? (örn: westus)\n" +
                                   "3. Speech Service kaynağınız aktif mi?\n" +
                                   "4. İnternet bağlantınız var mı?\n\n" +
                                   "Detay: " + e.ErrorDetails;
                }
                else
                {
                    errorMessage += "Detay: " + e.ErrorDetails;
                }
                
                MessageBox.Show(errorMessage, 
                    "Azure Speech Hatası", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        /// <summary>
        /// Oturum durduğunda çalışır
        /// </summary>
        private void Recognizer_SessionStopped(object sender, SessionEventArgs e)
        {
            isRecording = false;
            if (labelStatus.InvokeRequired)
            {
                labelStatus.Invoke(new Action(() =>
                {
                    labelStatus.Text = "Durum: Durduruldu";
                    buttonStart.Enabled = true;
                    buttonStop.Enabled = false;
                }));
            }
        }

        /// <summary>
        /// Başlat butonuna tıklanınca çalışır
        /// Konuşma tanımayı başlatır
        /// </summary>
        private async void buttonStart_Click(object sender, EventArgs e)
        {
            try
            {
                if (!isRecording)
                {
                    // Konuşma tanımayı başlat
                    await recognizer.StartContinuousRecognitionAsync();
                    isRecording = true;

                    // Durumu göster
                    labelStatus.Text = "Durum: Dinleniyor...";
                    buttonStart.Enabled = false;
                    buttonStop.Enabled = true;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Başlatma hatası: " + ex.Message, 
                    "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        /// <summary>
        /// Durdur butonuna tıklanınca çalışır
        /// Konuşma tanımayı durdurur
        /// </summary>
        private async void buttonStop_Click(object sender, EventArgs e)
        {
            try
            {
                if (isRecording)
                {
                    // Konuşma tanımayı durdur
                    await recognizer.StopContinuousRecognitionAsync();
                    isRecording = false;

                    // Durumu göster
                    labelStatus.Text = "Durum: Durduruldu";
                    buttonStart.Enabled = true;
                    buttonStop.Enabled = false;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Durdurma hatası: " + ex.Message, 
                    "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        /// <summary>
        /// Kaydet butonuna tıklanınca çalışır
        /// TextBox'taki metni dosyaya kaydeder
        /// </summary>
        private void buttonSave_Click(object sender, EventArgs e)
        {
            try
            {
                // Eğer kaydedilecek metin yoksa uyar
                if (string.IsNullOrWhiteSpace(textBoxResults.Text))
                {
                    MessageBox.Show("Kaydedilecek metin bulunamadı!", 
                        "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                // Dosya kaydetme dialogu aç
                using (SaveFileDialog saveDialog = new SaveFileDialog())
                {
                    saveDialog.Filter = "Metin Dosyası (*.txt)|*.txt";
                    saveDialog.FileName = "SpeechToText_" + 
                        DateTime.Now.ToString("yyyyMMdd_HHmmss");
                    
                    if (saveDialog.ShowDialog() == DialogResult.OK)
                    {
                        // Metni dosyaya kaydet
                        File.WriteAllText(saveDialog.FileName, textBoxResults.Text);
                        
                        MessageBox.Show("Metin başarıyla kaydedildi: " + saveDialog.FileName, 
                            "Başarılı", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Kaydetme hatası: " + ex.Message, 
                    "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        /// <summary>
        /// Temizle butonuna tıklanınca çalışır
        /// TextBox'ı temizler
        /// </summary>
        private void buttonClear_Click(object sender, EventArgs e)
        {
            textBoxResults.Clear();
            recognizedTextList.Clear();
        }

        /// <summary>
        /// Form kapatılırken çalışır
        /// Kaynakları temizler
        /// </summary>
        protected override void OnFormClosing(FormClosingEventArgs e)
        {
            try
            {
                if (isRecording)
                {
                    recognizer?.StopContinuousRecognitionAsync();
                }

                recognizer?.Dispose();
                audioConfig?.Dispose();
                // speechConfig dispose gerektirmez
            }
            catch (Exception ex)
            {
                MessageBox.Show("Kapanış hatası: " + ex.Message, 
                    "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            
            base.OnFormClosing(e);
        }
    }
}
