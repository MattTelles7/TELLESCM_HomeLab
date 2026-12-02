namespace HomeLab.Models;

public class ServiceCategory
{
    public int Id { get; set; }
    public required string Name { get; set; }
}

public class LabService
{
    public int Id { get; set; }
    public required string Name { get; set; }
    public required string Purpose { get; set; }
    public int ServiceCategoryId { get; set; }
    public ServiceCategory Category { get; set; } = null!;
    public List<ServiceNote> Notes { get; } = [];
}

public class FieldNote
{
    public int Id { get; set; }
    public required string Title { get; set; }
    public required string Action { get; set; }
}

public class ServiceNote
{
    public int LabServiceId { get; set; }
    public int FieldNoteId { get; set; }
    public FieldNote Note { get; set; } = null!;
}

public record CatalogPage(
    string? Search,
    int? Category,
    IReadOnlyList<ServiceCategory> Categories,
    IReadOnlyList<LabService> Services);
