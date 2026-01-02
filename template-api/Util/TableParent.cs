//version 1.0

namespace TemplateApi.Util;

public class TableParent
{
    public int Id { get; set; }
    public Guid UniqueId { get; set; }

    public DateTime Created { get; set; }
    public int Author { get; set; }
    public DateTime? Modified { get; set; }
    public int? Editor { get; set; }
}
