using System.ComponentModel.DataAnnotations;

namespace LostBlog.Models
{
    public class Category
    {
        [Key]
        public int Id { get; set; }

        [Required(ErrorMessage ="Category Name is Required")]
        [MaxLength(100, ErrorMessage ="Category Name cannot Exceed 200 characters")]
        public string Name { get; set; }

        public string? Description { get; set; }

        public ICollection<Post> Posts { get; set; }
    }
}
