using System.Text.Json.Serialization;

namespace pnppklast.Models
{
    public class BookEntity
    {
        public Guid Id { get; set; } // нужен айдишник для каждой модели (почитать)

        public string Title { get; set; } = string.Empty; // описание
        public int Year { get; set; } = 0;
        public string Genre { get; set; } = string.Empty;
        public bool IsRead { get; set; }
        public Guid AuthorID { get; set; }
        
        [JsonIgnore]
        public AuthorEntity? Author { get; set; } // ссылается на bookentity, много книг могут иметь одного автора


    }

}
