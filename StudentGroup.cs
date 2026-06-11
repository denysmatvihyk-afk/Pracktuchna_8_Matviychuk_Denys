namespace Praktychna1
{
    public enum StorageFormat { Json, Txt, Csv }
    public class StudentGroup
    {
        // ... існуючі поля та властивості з ПР1-7 ...
        private List<Student> _students = new List<Student>();
        private FileManager _fileManager = new FileManager();
        public void Save(string path, StorageFormat format)
        {
            switch (format)
            {
                case StorageFormat.Json:
                    _fileManager.SaveToJson(_students, path);
                    break;
                case StorageFormat.Txt:
                    string content = string.Join(Environment.NewLine, _students.Select(s => s.ToString()));
                    _fileManager.SaveToText(content, path);
                    break;
            }
            _fileManager.LogAction($"Групу збережено у форматі {format}");
        }
        public void ExportGradesToCsv(string path)
        {
            _fileManager.ExportToCsv(_students, path);
            _fileManager.LogAction("Виконано експорт оцінок у CSV");
        }
    }
}
