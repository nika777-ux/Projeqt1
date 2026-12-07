
using System;
using System.Collections.Generic;
using System.IO;
using System.Text.Json;

namespace Projeqt.Models
{
    internal class JsonManeger
    {
        private readonly string filePath =
            @"C:\Users\User\OneDrive\Desktop\student.txt";

     
        public void SaveStudents(List<Student> students)
        {
            try
            {
                string json = JsonSerializer.Serialize(
                    students,
                    new JsonSerializerOptions
                    {
                        WriteIndented = true
                    }
                );

                WriteTextAtomically(json);

                Console.WriteLine("Students saved successfully!");
                Console.WriteLine("File location: " + filePath);
            }
            catch (Exception ex)
            {
                Console.WriteLine("Saving error: " + ex.Message);
                throw;
            }
        }

        public List<Student> LoadStudents()
        {
            if (!File.Exists(filePath))
            {
                ResetFile();
                return new List<Student>();
            }

            try
            {
                string json = File.ReadAllText(filePath);

                if (string.IsNullOrWhiteSpace(json))
                {
                    ResetFile();
                    return new List<Student>();
                }

                List<Student>? students =
                    JsonSerializer.Deserialize<List<Student>>(json);

                return students ?? new List<Student>();
            }
            catch (JsonException ex)
            {
                Console.WriteLine("JSON error: " + ex.Message);

                string backupPath = filePath +
                    ".invalid-" +
                    DateTime.Now.ToString("yyyyMMddHHmmssfff") +
                    ".bak";

                File.Copy(filePath, backupPath, true);

                ResetFile();

                Console.WriteLine("Backup created!");
                return new List<Student>();
            }
        }

        private void ResetFile()
        {
            string? directory = Path.GetDirectoryName(filePath);

            if (!string.IsNullOrEmpty(directory))
            {
                Directory.CreateDirectory(directory);
            }

            File.WriteAllText(filePath, "[]");
        }

        private void WriteTextAtomically(string content)
        {
            string temporaryPath = filePath +
                ".tmp-" + Guid.NewGuid().ToString("N");

            try
            {
                File.WriteAllText(temporaryPath, content);

                File.Move(temporaryPath, filePath, true);
            }
            finally
            {
                if (File.Exists(temporaryPath))
                {
                    File.Delete(temporaryPath);
                }
            }
        }
    }
}
