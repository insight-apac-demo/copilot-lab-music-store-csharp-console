using System.Text.Json;

namespace MusicStore
{
    public class MusicStoreRepository
    {
        public virtual List<Album> Albums { get; set; }

        public MusicStoreRepository()
        {
            // Load data from output folder so execution works from build or test directories.
            var path = Path.Combine(AppContext.BaseDirectory, "albums.json");
            if (!File.Exists(path))
            {
                throw new FileNotFoundException("Could not find albums.json in the application output directory.", path);
            }

            var file = File.ReadAllText(path);
            Albums = JsonSerializer.Deserialize<List<Album>>(file) ?? new List<Album>();
        }
    }
}
