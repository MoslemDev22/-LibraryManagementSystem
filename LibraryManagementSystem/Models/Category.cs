using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace LibraryManagementSystem.Models
{
    public class Category
    {
        public Category()
        {
            Books = new HashSet<Book>();
        }

        public int Id { get; set; }

        [Required(ErrorMessage = "نام دسته‌بندی الزامی است")]
        [StringLength(100, ErrorMessage = "نام دسته‌بندی نباید بیشتر از ۱۰۰ کاراکتر باشد")]
        public string Name { get; set; }

        public virtual ICollection<Book> Books { get; set; }
    }
}