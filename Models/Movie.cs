using System.ComponentModel.DataAnnotations;

namespace days7.Models
{
    public class Movie
    {
        public int Id { get; set; }
        [Required]
        public string Name { get; set; }
        [DataType(DataType.Date)]
        public DateTime ReleaseData { get; set; }
        public int GenreId { get; set; }
        public Genre Genre { get; set; }
    }
}
