using System.ComponentModel.DataAnnotations;

namespace DataBaseApp3.Models;

public class Person
{
    //prop + tab
    [Key]
    public int Id { get; set; }
    public string? Name { get; set; }
    [Required]
    public string Family { get; set; }
    public int Age { get; set; } = 15;

    public string? Img { get; set; }

}
