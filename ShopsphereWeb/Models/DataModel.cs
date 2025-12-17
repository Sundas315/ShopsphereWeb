
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ShopsphereWeb.Models
{
    public class DataModel
    {
        [Key]
        public int CustId { get; set; }
        [Required]
        [StringLength(25)]
        [Column(TypeName = "Varchar(25)")]
        public string FName { get; set; }
        [Column(TypeName = "Varchar(50)")]
        [Required]
        [StringLength(50, MinimumLength = 3)]
        public string LName { get; set; }
        [Required]
        [EmailAddress]
        [Column(TypeName = "Varchar(50)")]

        public string Email { get; set; }
        [Required]
        [StringLength(11)]
        [Column(TypeName = "Varchar(255)")]

        public string Phone { get; set; }
        [Required]
        [StringLength(50, MinimumLength = 8)]
        [Column(TypeName = "Varchar(40)")]

        public string password { get; set; }
        [Required]
        [StringLength(50, MinimumLength = 8)]
        [Column(TypeName = "Varchar(50)")]

        public string CNPass { get; set; }
        [Column(TypeName = "Varchar(50)")]
        [Required]
        [StringLength(50, MinimumLength = 6)]
        public string Address { get; set; }

    }
}