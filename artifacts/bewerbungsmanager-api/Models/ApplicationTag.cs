using System.ComponentModel.DataAnnotations;

namespace BewerbungsManager.Models;

public class ApplicationTag
{
    public Guid Id { get; set; } = Guid.NewGuid();

    public Guid ApplicationId { get; set; }
    public Application Application { get; set; } = null!;

    [Required, MaxLength(100)]
    public string Tag { get; set; } = string.Empty;
}
