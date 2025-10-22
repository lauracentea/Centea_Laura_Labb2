using System.ComponentModel.DataAnnotations.Schema;

namespace Centea_Laura_Labb2.Models
{
    public class Book
    {
        [Display(Name = "Book Title")]
        public int ID { get; set; }
        public string Title { get; set; }
        [Column(TypeName = "decimal(6,2)")]
        public string Author { get; set; }
        public decimal Price { get; set; }
    }

}
