using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace SutdentInfoSystem.Models
{
    public class Library
    {
        [Key]
        public int LibraryId { get; set; }

        [Required]
        [StringLength(200)]
        public string Name { get; set; }

        [Required]
        [StringLength(200)]
        public string Location { get; set; }
        #region Relationship with books 1-m
        public ICollection<Book>books { get; set; } 
        #endregion

    }
}

