// Program.cs - Ana giriş noktası
// Bu dosya uygulamanın başlangıç noktasıdır

using System;
using System.Windows.Forms;

namespace SpeechToText
{
    internal static class Program
    {
        /// <summary>
        /// Uygulamanın ana giriş noktası.
        /// Windows Forms uygulamasını başlatır.
        /// </summary>
        [STAThread]
        static void Main()
        {
            // Windows Forms'un görsel stilleri için gerekli
            ApplicationConfiguration.Initialize();
            
            // Ana formu başlat
            Application.Run(new Form1());
        }
    }
}
