using System.Text.Json.Serialization;


namespace pnppklast.Models
{
    public class AuthorEntity
    {
        public Guid Id { get; set; } // нужен айдишник для каждой модели (почитать)

        public string Name { get; set; } = string.Empty; // описание
        public string Country { get; set; } = string.Empty;

        [JsonIgnore]
        public List<BookEntity> Books { get; set; } = []; // ссылается на bookentity

    }
}
