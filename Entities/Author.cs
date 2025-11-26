using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace MiniLibraryAPI.Entities;
[Table("BookAuthors")]
public class Author : BaseEntity
{
    [MaxLength(100)]
    public string FirstName { get; set; }
    [Length(1,100)]
    public string LastName { get; set; }
}