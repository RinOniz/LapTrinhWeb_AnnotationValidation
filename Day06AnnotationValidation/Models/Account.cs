using Microsoft.AspNetCore.Mvc;
using System.ComponentModel.DataAnnotations;

namespace Day06AnnotationValidation.Models
{
    public class Account
    {
        [Key]
        public int Id { get; set; }

        [
            Display(Name = "Ho va ten"),
            Required(ErrorMessage = "Ho khong duoc de trong"),
            MinLength(6, ErrorMessage = "Ho ten it nhat la 6 ky tu"),
            MaxLength(20, ErrorMessage = "Ho ten toi da 20 ky tu")
        ]
        public string FullName { get; set; }

        [
            Display(Name = "Dia chi Email"),
            Required(ErrorMessage = "Dia chi email khong duoc de trong"),
            EmailAddress(ErrorMessage = "Dia chi email khong dung dinh dang"),
            DataType(DataType.EmailAddress)
        ]
        public string Email {  get; set; }

        [
            Display(Name = "So dien thoai"),
            DataType(DataType.PhoneNumber),
            Remote(action: "VerifyPhone", controller: "Account"),
            Required(ErrorMessage = "So dien thoai khong duoc de trong")
        ]
        public string Phone {  get; set; }

        [
            Display(Name = "Dia chi thuong tru"),
            Required(ErrorMessage = "Dia chi khong duoc de trong"),
            StringLength(35, ErrorMessage = "Dia chi qua khong vuot qua 35 ky tu "),
        ]
        public string Address { get; set; }

        [
            Display(Name = "Anh dai dien"),
        ]
        public string Avatar {  get; set; }

        [
            Display(Name = "Ngay sinh"),
            Required(ErrorMessage = "Ngày sinh không được để trống"),
            DataType(DataType.Date)
        ]
        public DateTime Birthday { get; set; }

        [
            Display(Name = "Gioi tinh"),
        ]
        public string Gender { get; set; }

        [
            Display(Name = "Mat khau"),
            DataType(DataType.Password),
        ]
        public string Password { get; set; }

        [
            Display(Name = "Link Facebook ca nhan"),
            Required(ErrorMessage = "Link Facebook khong duoc de trong"),
            Url(ErrorMessage = "Url phải đúng định dạng bao gồm http hoặc https")
        ]
        public string Facebook {  get; set; }
    }
}
