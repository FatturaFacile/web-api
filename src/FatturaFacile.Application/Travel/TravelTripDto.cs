// <copyright file="TravelTripDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json.Serialization;

namespace FatturaFacile.Application.Travel;

/// <summary>A business trip as returned to clients.</summary>
public sealed record TravelTripDto
{
    /// <summary>Gets the identifier.</summary>
    public Guid Id { get; init; }

    /// <summary>Gets the number.</summary>
    public string Number { get; init; } = string.Empty;

    /// <summary>Gets the travelling employee.</summary>
    public Guid UserId { get; init; }

    /// <summary>Gets the employee data.</summary>
    public TravelEmployeeDto? Employee { get; init; }

    /// <summary>Gets the purpose.</summary>
    public string Purpose { get; init; } = string.Empty;

    /// <summary>Gets the destination city.</summary>
    public string DestinationCity { get; init; } = string.Empty;

    /// <summary>Gets the destination country.</summary>
    public string DestinationCountry { get; init; } = string.Empty;

    /// <summary>Gets the first day.</summary>
    public DateOnly StartDate { get; init; }

    /// <summary>Gets the last day.</summary>
    public DateOnly EndDate { get; init; }

    /// <summary>Gets the departure time.</summary>
    public string? DepartureTime { get; init; }

    /// <summary>Gets the return time.</summary>
    public string? ReturnTime { get; init; }

    /// <summary>Gets the currency.</summary>
    public string Currency { get; init; } = string.Empty;

    /// <summary>Gets the jurisdiction of the rates.</summary>
    public string RateJurisdiction { get; init; } = string.Empty;

    /// <summary>Gets the estimated budget.</summary>
    public decimal EstimatedBudget { get; init; }

    /// <summary>Gets the advance asked for.</summary>
    public decimal AdvanceAmount { get; init; }

    /// <summary>Gets the day the advance was paid.</summary>
    public DateOnly? AdvancePaidAt { get; init; }

    /// <summary>Gets the status.</summary>
    public string Status { get; init; } = string.Empty;

    /// <summary>Gets when the trip was submitted.</summary>
    public DateTime? SubmittedAt { get; init; }

    /// <summary>Gets the approver.</summary>
    public Guid? ApprovedBy { get; init; }

    /// <summary>Gets when the trip was approved.</summary>
    public DateTime? ApprovedAt { get; init; }

    /// <summary>Gets who rejected the trip.</summary>
    public Guid? RejectedBy { get; init; }

    /// <summary>Gets when the trip was rejected.</summary>
    public DateTime? RejectedAt { get; init; }

    /// <summary>Gets the reason of the rejection.</summary>
    public string? RejectionReason { get; init; }

    /// <summary>Gets when the trip was completed.</summary>
    public DateTime? CompletedAt { get; init; }

    /// <summary>Gets when the trip was reconciled.</summary>
    public DateTime? ReconciledAt { get; init; }

    /// <summary>Gets who reconciled the trip.</summary>
    public Guid? ReconciledBy { get; init; }

    /// <summary>Gets the frozen total of the expenses.</summary>
    public decimal? ReconciledExpensesTotal { get; init; }

    /// <summary>Gets the frozen total of the per diem.</summary>
    public decimal? ReconciledPerDiemTotal { get; init; }

    /// <summary>Gets the frozen total of the mileage.</summary>
    public decimal? ReconciledMileageTotal { get; init; }

    /// <summary>Gets the frozen advance.</summary>
    public decimal? ReconciledAdvanceTotal { get; init; }

    /// <summary>Gets the frozen balance.</summary>
    public decimal? ReconciledBalance { get; init; }

    /// <summary>Gets the direction of the balance.</summary>
    public string? ReconciledDirection { get; init; }

    /// <summary>Gets the itinerary legs; sent with the single trip only (the routes that write them follow in T1-191).</summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public IReadOnlyList<object>? Legs { get; init; }

    /// <summary>Gets the per-diem days; sent with the single trip only (the routes that write them follow in T1-191).</summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public IReadOnlyList<object>? PerDiemDays { get; init; }

    /// <summary>Gets the mileage claims; sent with the single trip only (the routes that write them follow in T1-191).</summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public IReadOnlyList<object>? MileageClaims { get; init; }

    /// <summary>Gets when the trip was created.</summary>
    public DateTime? CreatedAt { get; init; }
}
