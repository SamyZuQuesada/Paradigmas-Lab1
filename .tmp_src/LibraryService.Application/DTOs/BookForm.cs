using Newtonsoft.Json;

namespace LibraryService.Application.DTOs
{
    public class BookForm
    {
        [JsonProperty("id")]
        public int Id { get; set; }

        [JsonProperty("name")]
        public string Name { get; set; } = string.Empty;

        [JsonProperty("category")]
        public string Category { get; set; } = string.Empty;

        [JsonProperty("libraryId")]
        public int LibraryId { get; set; }
    }
}
