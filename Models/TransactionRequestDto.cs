using System.ComponentModel.DataAnnotations;

namespace FinTrack.Api.Models
{
    public class CreateTransactionRequest
    {
        public int? Id { get; set; }
        [Required]
        [RegularExpression("^(Success|Failed|Pending)",ErrorMessage ="Status should be either Success of Failed or Pending")]
        public string Status { get; set; }
        [Required(ErrorMessage ="Category is Required")]
        [StringLength(100,ErrorMessage ="Category Name should be within 50 Characters")]
        
        public string Category { get; set; }
        [Range(1,1000000,ErrorMessage ="Amount should be within 1 to 1000000")]
        public decimal Amount { get; set; }
        [Required(ErrorMessage = "Category is Required")]
        [StringLength(100,MinimumLength=3, ErrorMessage = "Category Name should be within 50 Characters")]
        public string Description { get; set; }
    }
}
