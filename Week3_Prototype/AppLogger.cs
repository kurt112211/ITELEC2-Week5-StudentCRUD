using System;
using System.IO;
using System.Windows.Forms;

namespace Week3_Prototype
{
    public static class AppLogger
    {
        public static string AppFolder =>
            Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), "StudentRecordManager");

        public static string LogFilePath => Path.Combine(AppFolder, "app.log");
        private static string SettingsFilePath => Path.Combine(AppFolder, "last_course.txt");

        public static void Log(string level, string message)
        {
            try
            {
                Directory.CreateDirectory(AppFolder);
                string line = $"{DateTime.Now:yyyy-MM-dd HH:mm:ss} | {level} | v{Application.ProductVersion} | {message}{Environment.NewLine}";
                File.AppendAllText(LogFilePath, line);
            }
            catch
            {
                // Avoid recursive failure if logging cannot write
            }
        }

        public static void SaveLastCourse(string course, out string? errorMessage)
        {
            errorMessage = null;
            try
            {
                Directory.CreateDirectory(AppFolder);
                File.WriteAllText(SettingsFilePath, course.Trim());
            }
            catch (UnauthorizedAccessException ex)
            {
                errorMessage = "Permission denied while saving your last selected course.";
                Log("ERROR", $"SaveLastCourse UnauthorizedAccess: {ex.Message}");
            }
            catch (IOException ex)
            {
                errorMessage = "File I/O error while saving your last selected course.";
                Log("ERROR", $"SaveLastCourse IOException: {ex.Message}");
            }
        }

        public static string LoadLastCourse()
        {
            try
            {
                if (File.Exists(SettingsFilePath))
                {
                    return File.ReadAllText(SettingsFilePath).Trim();
                }
            }
            catch (Exception ex) when (ex is UnauthorizedAccessException or IOException)
            {
                Log("WARN", $"LoadLastCourse failed: {ex.Message}");
            }
            return string.Empty;
        }
    }
}
