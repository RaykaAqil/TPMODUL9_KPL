using System;

namespace TP_MODUL9_103022400020
{
    using System;
    using System.IO;
    using System.Text.Json;

    namespace RuntimeConfigApp
    {
        public class ConfigData
        {
            public string satuan_suhu { get; set; }
            public int batas_hari_deman { get; set; }
            public string pesan_ditolak { get; set; }
            public string pesan_diterima { get; set; }
        }

        public class CovidConfig
        {
            public ConfigData config;
            private const string filePath = "covid_config.json";

            public CovidConfig()
            {
                try
                {
                    ReadConfigFile();
                }
                catch (Exception)
                {
                    SetDefault();
                    WriteConfigFile();
                }
            }

            private void ReadConfigFile()
            {
                string jsonString = File.ReadAllText(filePath);
                config = JsonSerializer.Deserialize<ConfigData>(jsonString);
            }

            private void WriteConfigFile()
            {
                string jsonString = JsonSerializer.Serialize(config, new JsonSerializerOptions { WriteIndented = true });
                File.WriteAllText(filePath, jsonString);
            }

            private void SetDefault()
            {
                config = new ConfigData
                {
                    satuan_suhu = "celcius",
                    batas_hari_deman = 14,
                    pesan_ditolak = "Anda tidak diperbolehkan masuk ke dalam gedung ini",
                    pesan_diterima = "Anda dipersilahkan untuk masuk ke dalam gedung ini"
                };
            }

            public void UbahSatuan()
            {
                if (config.satuan_suhu == "celcius")
                    config.satuan_suhu = "fahrenheit";
                else
                    config.satuan_suhu = "celcius";

                WriteConfigFile();
            }
        }

        class Program
        {
            static void Main(string[] args)
            {
                CovidConfig covidConfig = new CovidConfig();

                JalankanAplikasi(covidConfig);

                Console.WriteLine("\n--- Mengubah Satuan Suhu ---");
                covidConfig.UbahSatuan();

                JalankanAplikasi(covidConfig);
            }

            static void JalankanAplikasi(CovidConfig appConfig)
            {
                var cfg = appConfig.config;

                Console.Write($"Berapa suhu badan anda saat ini? Dalam nilai <{cfg.satuan_suhu}>: ");
                double suhu = Convert.ToDouble(Console.ReadLine());

                Console.Write("Berapa hari yang lalu (perkiraan) anda terakhir memiliki gejala deman? ");
                int hariDemam = Convert.ToInt32(Console.ReadLine());

                bool kondisiSuhu = false;
                if (cfg.satuan_suhu == "celcius")
                {
                    kondisiSuhu = suhu >= 36.5 && suhu <= 37.5;
                }
                else if (cfg.satuan_suhu == "fahrenheit")
                {
                    kondisiSuhu = suhu >= 97.7 && suhu <= 99.5;
                }

                bool kondisiHari = hariDemam < cfg.batas_hari_deman;

                if (kondisiSuhu && kondisiHari)
                {
                    Console.WriteLine(cfg.pesan_diterima);
                }
                else
                {
                    Console.WriteLine(cfg.pesan_ditolak);
                }
            }
        }
    }
}