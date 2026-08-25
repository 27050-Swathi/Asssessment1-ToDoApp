using System.Text.Json;
using System.Text.Json.Serialization;

namespace Assessment1_ToDoApp.Persistence.FileManager
{
    public class JSONFileManager<T>
    {
        private readonly string _filePath;
        private readonly JsonSerializerOptions _options;

        public JSONFileManager(string filePath)
        {
            _filePath = filePath;
            _options = new JsonSerializerOptions()
            {
                WriteIndented = true,
                Converters = {new JsonStringEnumConverter()}
            };
        }

        /// <summary>
        /// Loads data from the file.
        /// </summary>
        /// <returns>List of data</returns>
        public IEnumerable<T> LoadData()
        {
            if (!File.Exists(_filePath))
            {
                return new List<T>();
            }

            string jsonValues = File.ReadAllText(_filePath);

            if (string.IsNullOrWhiteSpace(jsonValues))
            {
                return new List<T>();
            }

            return JsonSerializer.Deserialize<List<T>>(jsonValues, _options) ?? new List<T>();
        }

        /// <summary>
        /// Stores data into the file.
        /// </summary>
        /// <param name="list">Todo list.</param>
        public void SaveData(IEnumerable<T> list)
        {
            string jsonValues = JsonSerializer.Serialize(list, _options);
            File.WriteAllText(this._filePath, jsonValues);
        }
    }
}
