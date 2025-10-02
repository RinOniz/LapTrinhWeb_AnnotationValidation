using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text.RegularExpressions;

namespace AssignmentDay06.Models
{
    public class Product : IValidatableObject
    {
        [Key]
        public int Id { get; set; }

        [
            Display(Name = "Tên sản phẩm"),
            Required(ErrorMessage = "Tên sản phẩm không được để trống"),
            StringLength(150, MinimumLength = 6, ErrorMessage = "Độ dài ký tự phải từ 6 đến 150 ký tự")
        ]
        public string Name { get; set; }

        public string Image { get; set; }

        [NotMapped] // Không lưu vào DB, chỉ để bind file upload
        [Display(Name = "Ảnh đại diện")]
        [Required(ErrorMessage = "Không được để trống ảnh đại diện")]
        public IFormFile FileUpload { get; set; }

        [
            Display(Name = "Giá sản phẩm"),
            Required(ErrorMessage = "Giá sản phẩm không được để trống"),
            Range(100000, double.MaxValue, ErrorMessage = "Giá phải lớn hơn hoặc bằng 100000")
        ]
        public float Price { get; set; }

        [
            Display(Name = "Giá sau khi giảm giá"),
            Required(ErrorMessage = "Giá sale không được để trống")
        ]
        public float SalePrice { get; set; }

        [
            Display(Name = "Mô tả sản phẩm"),
            Required(ErrorMessage = "Mô tả sản phẩm không được để trống"),
            MaxLength(1500, ErrorMessage = "Mô tả sản phẩm không được vượt quá 1500 ký tự")
        ]
        public string Description { get; set; }

        [
            Display(Name = "Id thư mục"),
            Required(ErrorMessage = "Id thư mục không được để trống")
        ]
        public int CategoryId { get; set; }

        [ForeignKey("CategoryId")]
        public Category Category { get; set; }

        public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
        {
            if(SalePrice >= Price * 0.9)
            {
                yield return new ValidationResult(
                    "Giá khuyến mãi phải nhỏ hơn ít nhất 10% so với giá gốc",
                    new[] { "SalePrice" });
            }

            string[] badwords = { "die", "admin", "fuck" };
            foreach(var word in badwords)
            {
                if(!String.IsNullOrEmpty(Description) && Regex.IsMatch(Description, word, RegexOptions.IgnoreCase))
                {
                    yield return new ValidationResult(
                        "Mô tả chứa ngôn ngữ không phù hợp",
                        new[] { "Description" });
                }
            }
        }
    }
}
