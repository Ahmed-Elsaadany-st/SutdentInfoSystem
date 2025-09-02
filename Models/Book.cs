using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace SutdentInfoSystem.Models
{
    public class Book
    {
        [Key]
        public int BookId { get; set; }

        [Required]
        [StringLength(200)]
        public string Title { get; set; }

        [Required]
        [StringLength(200)]
        public string Author { get; set; }

        [Required]
        [StringLength(20)]
        public string ISBN { get; set; }

        #region Library Contains many books
        public int LibraryId { get; set; }

        [ForeignKey(nameof(LibraryId))]
        public Library Library { get; set; }
        #endregion
        #region Loans Relationship
        public ICollection<BookLoans> BookLoans { get; set; }
        #endregion
    }
}
