using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.Json;

namespace Praktychna1
{
    internal class FileManager
    {
        // 1.1. Робота з текстом (StreamWriter/StreamReader)
        public void SaveToText(string content, string filePath)
        {
            using (StreamWriter writer = new StreamWriter(filePath))
            {
                writer.Write(content);
            }
        }
        public string ReadFromText(string filePath)
        {
            if (!File.Exists(filePath)) throw new FileNotFoundException("Файл не знайдено");
            using (StreamReader reader = new StreamReader(filePath))
            {
                return reader.ReadToEnd();
            }
        }
        // 1.2. Робота з JSON (Generic методи)
        public void SaveToJson<T>(T data, string filePath)
        {
            var options = new JsonSerializerOptions { WriteIndented = true };
            string json = JsonSerializer.Serialize(data, options);
            File.WriteAllText(filePath, json);
        }
        public T LoadFromJson<T>(string filePath)
        {
            if (!File.Exists(filePath)) throw new FileNotFoundException();
            string json = File.ReadAllText(filePath);
            return JsonSerializer.Deserialize<T>(json);
        }
        // 1.3. Експорт у CSV (Варіант для оцінок)
        public void ExportToCsv(List<Student> students, string filePath)
        {
            using (StreamWriter sw = new StreamWriter(filePath))
            {
                sw.WriteLine("FullName;RecordBookNumber;AverageGrade");
                foreach (var s in students)
                {
                    sw.WriteLine($"{s.FullName};{s.RecordBookNumber};{s.AverageGrade}");




                }
            }
        }
        // 1.4. Управління бекапами та логами
        public void CreateBackup(string sourcePath, string backupDir)
        {
            if (!Directory.Exists(backupDir)) Directory.CreateDirectory(backupDir);
            string fileName = Path.GetFileNameWithoutExtension(sourcePath);
            string extension = Path.GetExtension(sourcePath);
            string destPath = Path.Combine(backupDir, $"{fileName}_backup_{DateTime.Now:yyyyMMdd_HHmmss}{extension}");
            File.Copy(sourcePath, destPath, true);
        }
        public void CleanOldBackups(string backupDir, int daysOld)
        {
            DirectoryInfo di = new DirectoryInfo(backupDir);
            foreach (FileInfo file in di.GetFiles())
            {
                if (file.CreationTime < DateTime.Now.AddDays(-daysOld))
                {
                    file.Delete();
                }
            }
        }
        // Індивідуальний варіант 1: Логування дій
        public void LogAction(string message)
        {
            string logDir = "Logs";
            if (!Directory.Exists(logDir)) Directory.CreateDirectory(logDir);
            string logPath = Path.Combine(logDir, "activity.log");

            // Ротація логів, якщо файл > 1MB
            if (File.Exists(logPath) && new FileInfo(logPath).Length > 1024 * 1024)
            {
                string archivePath = Path.Combine(logDir, $"log_archive_{DateTime.Now:yyyyMMdd}.log");
                File.Move(logPath, archivePath);
            }
            File.AppendAllText(logPath, $"[{DateTime.Now:G}] {message}{Environment.NewLine}");
        }
    }
}










