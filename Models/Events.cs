namespace DotnetPractice.Models;
using System.ComponentModel.DataAnnotations.Schema;
public class Event
{
    public int Id { get; set; }
    public required string Name { get; set; }
    public required string Description { get; set; }
    public bool Active { get; set; }
    [Column("created_at")]
    public DateTime CreatedAt { get; set; }
}