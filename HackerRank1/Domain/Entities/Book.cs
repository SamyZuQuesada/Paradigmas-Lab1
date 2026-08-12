using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;

namespace LibraryService.Domain.Entities
{
    public class Book
    {
        [Key]
        public int Id { get; set; }

        public string? Name { get; set; }

        public string? Category { get; set; }

        public int LibraryId { get; set; }

        [JsonIgnore]
        [Newtonsoft.Json.JsonIgnore]
        public Library? Library { get; set; }
    }
}
