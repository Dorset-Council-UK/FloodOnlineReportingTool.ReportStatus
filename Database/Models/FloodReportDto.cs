using FloodOnlineReportingTool.Contracts.Shared;

namespace FloodOnlineReportingTool.Database.Models;

public record FloodReportDto
{
    public required Guid Id { get; init; }
    public required string Reference { get; init; }
    public required Guid RecordStatus { get; set; }
    public required Customer ResponsibleCustomers { get; set; }

    // Other properties
    public required ICollection<FloodReportSource> SourceRecords { get; set; }
}