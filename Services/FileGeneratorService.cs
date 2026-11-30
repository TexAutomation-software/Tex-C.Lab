using GZSoft.Tex.Controller.Interface;
using System;
using System.IO;
using System.Diagnostics;
using System.Security.Cryptography;

namespace PCRA.Services
{
    internal class FileGeneratorService {
        private readonly AppSettingsService _settings;
        
        public FileGeneratorService(AppSettingsService settings) {
            _settings = settings;
        }

        private string BuildOutputPath(string filename) {
            Directory.CreateDirectory(_settings.OutputFolder);
            return Path.Combine(_settings.OutputFolder,filename);
        }

        private void OpenOutputFolder()
        {
            // File generation has already succeeded; failure to launch the file
            // manager must not turn that success into an application error.
            try
            {
                string folder = Path.GetFullPath(_settings.OutputFolder);
                string launcher = OperatingSystem.IsWindows()
                    ? "explorer.exe"
                    : OperatingSystem.IsMacOS() ? "open" : "xdg-open";

                Process.Start(new ProcessStartInfo(launcher, folder)
                {
                    UseShellExecute = false
                });
            }
            catch (Exception ex) when (
                ex is System.ComponentModel.Win32Exception ||
                ex is InvalidOperationException ||
                ex is IOException)
            {
                // Best effort only.
            }
        }

        public void GenerateLoginFile(IController controller, string password) {
            if (password == null || password == "") {
                return;
            }
            ICryptService service = (ICryptService)controller.GetControllerService(typeof(ICryptService));

            byte[] iv = new byte[16];
            using (var rng = RandomNumberGenerator.Create())
                rng.GetBytes(iv);

            byte[] encrypted = service.AesEncrypt(password, iv); 

            string path = BuildOutputPath("LOGIN.ENC");
            using (FileStream fs = File.Create(path)) {
                fs.Write(iv, 0, iv.Length);
                fs.Write(encrypted, 0, encrypted.Length);
            }
            OpenOutputFolder();
        }

        public void GenerateChangePasswordFile(IController controller, string password) {
            if (password == null || password == "") {
                return;
            }
            ICryptService service = (ICryptService)controller.GetControllerService(typeof(ICryptService));

            byte[] iv = new byte[16];
            using (var rng = RandomNumberGenerator.Create())
                rng.GetBytes(iv);

            byte[] encrypted = service.AesEncrypt(password, iv);

            string path = BuildOutputPath("CHANGEPWD.ENC");
            using (FileStream fs = File.Create(path)) {
                fs.Write(iv, 0, iv.Length);
                fs.Write(encrypted, 0, encrypted.Length);
            }
            OpenOutputFolder();
        }

        public void GenerateResetPasswordFile(IController controller, byte[] mac, long utcTime)
        {
            ICryptService service = (ICryptService)controller.GetControllerService(typeof(ICryptService));

            byte[] iv = new byte[16];
            using (var rng = RandomNumberGenerator.Create())
                rng.GetBytes(iv);

            byte[] dati = new byte[32];
            long magic = 0x7E3A10B3;

            // Magic Number
            dati[0] = (byte)(magic >> 24);
            dati[1] = (byte)(magic >> 16);
            dati[2] = (byte)(magic >> 8);
            dati[3] = (byte)magic;

            // Mac Address
            for (int i = 0; i < 6; i++)
                dati[i+4] = mac[i];

            // Time
            dati[10] = (byte)(utcTime >> 24);
            dati[11] = (byte)(utcTime >> 16);
            dati[12] = (byte)(utcTime >> 8);
            dati[13] = (byte)utcTime;

            byte[] encrypted = service.AesEncrypt(dati, iv);
            string path = BuildOutputPath("RESET.ENC");
            using (FileStream fs = File.Create(path))
            {
                fs.Write(iv, 0, iv.Length);
                fs.Write(encrypted, 0, encrypted.Length);
            }
            OpenOutputFolder();
        }

        public void GenerateCardParsFile(IController controller, string crdFileName) {
            if (crdFileName == null || crdFileName == "") {
                return;
            }
            ICryptService service = (ICryptService)controller.GetControllerService(typeof(ICryptService));

            byte[] iv = new byte[16];
            using (var rng = RandomNumberGenerator.Create())
                rng.GetBytes(iv);

            string path = BuildOutputPath("CARDPARS.ENC");

            using (FileStream input = File.OpenRead(crdFileName))
            using (FileStream output = File.Create(path))
            {
                // Scrivo l'IV nei primi 16 byte del file
                output.Write(iv, 0, iv.Length);
                service.AesEncrypt(input, output, iv);
            }

            OpenOutputFolder();
        }

        public void GenerateChecksumFile(IController controller, string binFileName) {
            if (binFileName == null || binFileName == "") {
                return;
            }
            ICryptService service = (ICryptService)controller.GetControllerService(typeof(ICryptService));

            byte[] iv = new byte[16];
            using (var rng = RandomNumberGenerator.Create())
                rng.GetBytes(iv);

            byte[] dati = new byte[32];

            using (FileStream fs = File.OpenRead(binFileName)) {
                fs.Seek(16, SeekOrigin.Begin); // byte 16-19
                fs.Read(dati, 0, 4);
            }

            byte[] encrypted = service.AesEncrypt(dati, iv);
            string path = BuildOutputPath("CHECKSUM.ENC");
            using (FileStream fs = File.Create(path)) {
                fs.Write(iv, 0, iv.Length);
                fs.Write(encrypted, 0, encrypted.Length);
            }
            OpenOutputFolder();
        }

        public void GenerateTempAuthFile(IController controller, byte[] mac, long utcTime)
        {
            ICryptService service = (ICryptService)controller.GetControllerService(typeof(ICryptService));

            byte[] iv = new byte[16];
            using (var rng = RandomNumberGenerator.Create())
                rng.GetBytes(iv);

            byte[] dati = new byte[32];
            long magic = 0x91CD77A8;

            // Magic Number
            dati[0] = (byte)(magic >> 24);
            dati[1] = (byte)(magic >> 16);
            dati[2] = (byte)(magic >> 8);
            dati[3] = (byte)magic;

            // Mac Address
            for (int i = 0; i < 6; i++)
                dati[i+4] = mac[i];

            // Time
            dati[10] = (byte)(utcTime >> 24);
            dati[11] = (byte)(utcTime >> 16);
            dati[12] = (byte)(utcTime >> 8);
            dati[13] = (byte)utcTime;

            byte[] encrypted = service.AesEncrypt(dati, iv);
            string path = BuildOutputPath("TEMPAUTH.ENC");
            using (FileStream fs = File.Create(path))
            {
                fs.Write(iv, 0, iv.Length);
                fs.Write(encrypted, 0, encrypted.Length);
            }
            OpenOutputFolder();
        }
    }
}
