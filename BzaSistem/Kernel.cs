using Cosmos.System.FileSystem;
using System;
using System.IO;
using System.Collections.Generic;
using Sys = Cosmos.System;

namespace BzaSistem
{
    
    public class Process
    {
        public int Id;
        public string Name;
        public string Path;
        public bool IsRunning;
    }

   
    public class ProcessManager
    {
        private List<Process> processes = new List<Process>();
        private int nextId = 1;

        public Process CreateProcess(string name, string path)
        {
            var proc = new Process
            {
                Id = nextId++,
                Name = name,
                Path = path,
                IsRunning = true
            };

            processes.Add(proc);
            return proc;
        }

        public List<Process> GetProcesses()
        {
            return processes;
        }

        public void KillProcess(int id)
        {
            foreach (var p in processes)
            {
                if (p.Id == id)
                {
                    p.IsRunning = false;
                }
            }
        }
    }

    public class Kernel : Sys.Kernel
    {
        CosmosVFS vfs;
        string currentUser = "guest";

        ProcessManager processManager = new ProcessManager();

        protected override void BeforeRun()
        {
            vfs = new CosmosVFS();
            Sys.FileSystem.VFS.VFSManager.RegisterVFS(vfs);

            Console.Clear();
            Console.WriteLine("BZA OS Baslatiliyor...");
            Console.WriteLine("VFS Yuklendi.\n");

            Login();
        }

        private void Login()
        {
            Console.WriteLine("--- SISTEM GIRISI ---");

            while (true)
            {
                Console.Write("Kullanici: ");
                string user = Console.ReadLine();

                Console.Write("Sifre: ");
                string pass = Console.ReadLine();

                if (user == "admin" && pass == "1234")
                {
                    currentUser = "admin";
                    Console.WriteLine("Hosgeldin admin!\n");
                    break;
                }
                else
                {
                    Console.WriteLine("Hatali giris! Tekrar deneyin.\n");
                }
            }
        }

        protected override void Run()
        {
            Console.ForegroundColor = ConsoleColor.Cyan;
            Console.Write($"[{currentUser}] >> ");
            Console.ResetColor();

            string input = Console.ReadLine();
            if (string.IsNullOrWhiteSpace(input)) return;

            ExecuteCommand(input);
        }

      
        private void ExecuteCommand(string input)
        {
            string[] commands = input.Split(' ');
            string cmd = commands[0].ToLower();

            try
            {
                switch (cmd)
                {
                    case "yardim":
                        ShowHelp();
                        break;

                    case "temizle":
                        Console.Clear();
                        break;

                    case "saat":
                        Console.WriteLine(DateTime.Now);
                        break;

                    case "yazdir":
                        if (commands.Length > 1)
                            Console.WriteLine(input.Substring(7));
                        break;

                    case "cikis":
                        Console.WriteLine("Sistem kapatiliyor...");
                        Sys.Power.Shutdown();
                        break;

                    case "sistem":
                        Console.WriteLine("RAM: " + Cosmos.Core.CPU.GetAmountOfRAM() + " MB");
                        Console.WriteLine("Cekirdek: Monolitik");
                        break;

                   

                    case "liste":
                        var files = Directory.GetFiles(@"0:\");
                        foreach (var file in files)
                            Console.WriteLine(file);
                        break;

                    case "olustur":
                        if (commands.Length > 1)
                        {
                            File.Create(@"0:\" + commands[1]).Close();
                            Console.WriteLine("Dosya olusturuldu.");
                        }
                        break;

                    case "oku":
                        if (commands.Length > 1)
                        {
                            string content = File.ReadAllText(@"0:\" + commands[1]);
                            Console.WriteLine(content);
                        }
                        break;

                    case "yaz":
                        if (commands.Length > 2)
                        {
                            string path = @"0:\" + commands[1];
                            string text = input.Substring(commands[0].Length + commands[1].Length + 2);

                            File.WriteAllText(path, text);
                            Console.WriteLine("Dosyaya yazildi.");
                        }
                        break;

                    case "sil":
                        if (commands.Length > 1)
                        {
                            string path = @"0:\" + commands[1];
                            if (File.Exists(path))
                            {
                                File.Delete(path);
                                Console.WriteLine($"{commands[1]} silindi.");
                            }
                            else
                            {
                                Console.WriteLine("Dosya bulunamadi.");
                            }
                        }
                        break;

                    case "ozellik":
                        if (commands.Length > 1)
                        {
                            var info = new FileInfo(@"0:\" + commands[1]);
                            Console.WriteLine("Dosya: " + info.Name);
                            Console.WriteLine("Boyut: " + info.Length + " bytes");
                        }
                        break;

                    case "duzenle":
                        if (commands.Length > 1)
                        {
                            string path = @"0:\" + commands[1];
                            Console.WriteLine("--- BZA Metin Editoru ---");
                            Console.WriteLine("Kaydetmek ve cikmak icin ':q' yazin.");
                            string fullText = "";
                            while (true)
                            {
                                string line = Console.ReadLine();
                                if (line == ":q") break;
                                fullText += line + "\n";
                            }
                            File.WriteAllText(path, fullText);
                            Console.WriteLine("Dosya kaydedildi.");
                        }
                        break;
                    case "tema":
                        if (commands.Length > 1)
                        {
                            if (commands[1] == "gece")
                            {
                                Console.BackgroundColor = ConsoleColor.Black;
                                Console.ForegroundColor = ConsoleColor.Gray;
                            }
                            else if (commands[1] == "matrix")
                            {
                                Console.BackgroundColor = ConsoleColor.Black;
                                Console.ForegroundColor = ConsoleColor.Green;
                            }
                            Console.Clear();
                            Console.WriteLine("Tema degistirildi.");
                        }
                        break;


                    

                    case "calistir":
                        if (commands.Length > 1)
                        {
                            string path = @"0:\" + commands[1];

                            if (File.Exists(path))
                            {
                                var proc = processManager.CreateProcess(commands[1], path);

                                Console.WriteLine($"Program baslatildi (PID: {proc.Id})");

                                var lines = File.ReadAllLines(path);

                                foreach (var line in lines)
                                {
                                    ExecuteCommand(line);
                                }

                                proc.IsRunning = false;
                            }
                            else
                            {
                                Console.WriteLine("Program bulunamadi!");
                            }
                        }
                        break;

                   

                    case "islemler":
                        var list = processManager.GetProcesses();

                        foreach (var p in list)
                        {
                            Console.WriteLine($"PID: {p.Id} | {p.Name} | Aktif: {p.IsRunning}");
                        }
                        break;

                    case "sonlandir":
                        if (commands.Length > 1)
                        {
                            int id = int.Parse(commands[1]);
                            processManager.KillProcess(id);
                            Console.WriteLine("Islem sonlandirildi.");
                        }
                        break;

                    default:
                        Console.ForegroundColor = ConsoleColor.Red;
                        Console.WriteLine("Bilinmeyen komut!");
                        Console.ResetColor();
                        break;
                }
            }
            catch (Exception ex)
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine("Hata: " + ex.Message);
                Console.ResetColor();
            }
        }

        private void ShowHelp()
        {
            Console.WriteLine("======= BZA OS KOMUT REHBERI =======");

            Console.WriteLine("\n[ SISTEM ]");
            Console.WriteLine("yardim        : Komutlari listeler");
            Console.WriteLine("temizle       : Ekrani temizler");
            Console.WriteLine("yazdir        : Yaziyi ekrana basar");
            Console.WriteLine("saat          : Sistem saatini gosterir");
            Console.WriteLine("sistem        : Donanim bilgisi");
            Console.WriteLine("tema [gece/matrix] : Arayuz rengini degistirir");
            Console.WriteLine("cikis         : Sistemi kapatir");

            Console.WriteLine("\n[ DOSYA YONETIMI ]");
            Console.WriteLine("liste         : Dosyalari listeler");
            Console.WriteLine("olustur x.txt : Dosya olusturur");
            Console.WriteLine("yaz [ad] [metin]: Dosyaya tek satir veri yazar");
            Console.WriteLine("duzenle [ad]     : Cok satirli metin editorunu acar");
            Console.WriteLine("oku x.txt     : Dosya okur");
            Console.WriteLine("ozellik [ad]  : Dosya boyutu ve bilgilerini gosterir");
            Console.WriteLine("sil [ad]      : Dosyayi kalici olarak siler");


            Console.WriteLine("\n[ PROGRAM & SUREC ]");
            Console.WriteLine("calistir x.app : Program calistirir");
            Console.WriteLine("islemler      : Calisan programlari gosterir");
            Console.WriteLine("sonlandir PID : Programi durdurur");
            Console.WriteLine("====================================");
        }
    }
}