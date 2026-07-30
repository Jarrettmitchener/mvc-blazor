using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace CustomWorkFlow.Models;

public class RequestType
{
    [Key]
    public int Id { get; set; }
    [StringLength(20, MinimumLength = 3)]
    public string Name { get; set; } = string.Empty;
    [StringLength(1000)]
    public string? Description { get; set; }  = string.Empty;
    
    [Column(TypeName = "jsonb")]
    public List<Stage> Stages { get; set; } = [];
    
}

public class Stage
{
    public string Name { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public bool SingleEditor { get; set; }
    public bool CanDeny { get; set; }
    public bool CanCancel { get; set; }
}