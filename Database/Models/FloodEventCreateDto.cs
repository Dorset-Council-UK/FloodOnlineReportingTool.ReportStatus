using FloodOnlineReportingTool.Contracts.Shared;
using System.Text.Json.Serialization;

namespace FloodOnlineReportingTool.Database.Models;

public record FloodEventCreateDto 
{
    [JsonPropertyName("customer")]
    public required Customer SendingCustomer { get; init; }
    public required string Reference { get; init; }
    public required string Title { get; init; }
    public required Guid RecordStatus { get; init; }
    public required Guid FloodStatus { get; init; }
    public required Guid InvestigationStatus { get; init; }

    public IReadOnlyCollection<string>? LinkedFloodReports { get; init; }

    public required DateTimeOffset FloodStartDate { get; init; }
    public required DateTimeOffset FloodEndDate { get; init; }

    public required ICollection<Guid> FloodCauses { get; init; }  
    public required ICollection<Guid> Organisations { get; init; }
    public required ICollection<Guid> StatusFilter { get; init; }
}
