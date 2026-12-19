// <copyright file="TravelTrip.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.Travel;

/// <summary>
/// A business trip of an employee: the request, its approval, the advance and, once the trip is over, the reconciliation of
/// the advance against the per-diem days, the mileage claims and the linked expenses.
/// </summary>
public sealed class TravelTrip : BaseEnterpriseEntity, ITenantEntity, ICompanyEntity
{
    /// <inheritdoc/>
    public Guid? TenantId { get; private set; }

    /// <inheritdoc/>
    public Guid? CompanyId { get; private set; }

    /// <summary>Gets or sets the progressive number (TR-2027-0001).</summary>
    public string Number { get; set; } = string.Empty;

    /// <summary>Gets or sets the travelling employee.</summary>
    public Guid UserId { get; set; }

    /// <summary>Gets or sets the purpose.</summary>
    public string Purpose { get; set; } = string.Empty;

    /// <summary>Gets or sets the destination city.</summary>
    public string DestinationCity { get; set; } = string.Empty;

    /// <summary>Gets or sets the destination country (ISO 3166-1 alpha-2).</summary>
    public string DestinationCountry { get; set; } = string.Empty;

    /// <summary>Gets or sets the first day.</summary>
    public DateOnly StartDate { get; set; }

    /// <summary>Gets or sets the last day.</summary>
    public DateOnly EndDate { get; set; }

    /// <summary>Gets or sets the departure time (HH:mm).</summary>
    public string? DepartureTime { get; set; }

    /// <summary>Gets or sets the return time (HH:mm).</summary>
    public string? ReturnTime { get; set; }

    /// <summary>Gets or sets the currency.</summary>
    public string Currency { get; set; } = "EUR";

    /// <summary>Gets or sets the jurisdiction of the rates (see <see cref="TravelJurisdictions"/>).</summary>
    public string RateJurisdiction { get; set; } = TravelJurisdictions.Italy;

    /// <summary>Gets or sets the estimated budget.</summary>
    public decimal EstimatedBudget { get; set; }

    /// <summary>Gets or sets the advance asked for.</summary>
    public decimal AdvanceAmount { get; set; }

    /// <summary>Gets or sets the day the advance was paid.</summary>
    public DateOnly? AdvancePaidAt { get; set; }

    /// <summary>Gets or sets the status (see <see cref="TravelTripStatuses"/>).</summary>
    public string Status { get; set; } = TravelTripStatuses.Draft;

    /// <summary>Gets or sets when the trip was submitted.</summary>
    public DateTime? SubmittedAt { get; set; }

    /// <summary>Gets or sets the approver.</summary>
    public Guid? ApprovedBy { get; set; }

    /// <summary>Gets or sets when the trip was approved.</summary>
    public DateTime? ApprovedAt { get; set; }

    /// <summary>Gets or sets who rejected the trip.</summary>
    public Guid? RejectedBy { get; set; }

    /// <summary>Gets or sets when the trip was rejected.</summary>
    public DateTime? RejectedAt { get; set; }

    /// <summary>Gets or sets the reason of the rejection.</summary>
    public string? RejectionReason { get; set; }

    /// <summary>Gets or sets when the trip was completed.</summary>
    public DateTime? CompletedAt { get; set; }

    /// <summary>Gets or sets when the trip was reconciled.</summary>
    public DateTime? ReconciledAt { get; set; }

    /// <summary>Gets or sets who reconciled the trip.</summary>
    public Guid? ReconciledBy { get; set; }

    /// <summary>Gets or sets the frozen total of the expenses.</summary>
    public decimal? ReconciledExpensesTotal { get; set; }

    /// <summary>Gets or sets the frozen total of the per diem.</summary>
    public decimal? ReconciledPerDiemTotal { get; set; }

    /// <summary>Gets or sets the frozen total of the mileage.</summary>
    public decimal? ReconciledMileageTotal { get; set; }

    /// <summary>Gets or sets the frozen advance.</summary>
    public decimal? ReconciledAdvanceTotal { get; set; }

    /// <summary>Gets or sets the frozen balance.</summary>
    public decimal? ReconciledBalance { get; set; }

    /// <summary>Gets or sets the direction of the balance.</summary>
    public string? ReconciledDirection { get; set; }

    /// <inheritdoc/>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;

    /// <inheritdoc/>
    public void AssignCompany(Guid? companyId) => CompanyId = companyId;
}
