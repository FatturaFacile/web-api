// <copyright file="CreditCollectionCase.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.CreditManagement;

/// <summary>
/// A collection case: the overdue invoices of one customer worked by a collector along a dunning strategy; the Laravel table
/// "credit_collection_cases".
/// </summary>
public sealed class CreditCollectionCase : BaseEnterpriseEntity, ITenantEntity
{
    /// <summary>Gets the owning tenant.</summary>
    public Guid? TenantId { get; private set; }

    /// <summary>Gets or sets the customer.</summary>
    public Guid CustomerId { get; set; }

    /// <summary>Gets or sets the number of the case, "CC-2027-0001".</summary>
    public string CaseNumber { get; set; } = string.Empty;

    /// <summary>Gets or sets the status, one of <see cref="CreditCaseStatuses"/>.</summary>
    public string Status { get; set; } = CreditCaseStatuses.Open;

    /// <summary>Gets or sets the priority, one of <see cref="CreditCasePriorities"/>.</summary>
    public string Priority { get; set; } = CreditCasePriorities.Normal;

    /// <summary>Gets or sets the collector who works the case.</summary>
    public Guid? CollectorId { get; set; }

    /// <summary>Gets or sets the dunning strategy.</summary>
    public Guid? StrategyId { get; set; }

    /// <summary>Gets or sets the order of the last step that ran, zero before the first one.</summary>
    public int CurrentStepOrder { get; set; }

    /// <summary>Gets or sets the amount still owed on the invoices of the case.</summary>
    public decimal OutstandingAmount { get; set; }

    /// <summary>Gets or sets the currency.</summary>
    public string Currency { get; set; } = "EUR";

    /// <summary>Gets or sets the day the case was opened.</summary>
    public DateOnly OpenedOn { get; set; }

    /// <summary>Gets or sets the day of the next action.</summary>
    public DateOnly? NextActionOn { get; set; }

    /// <summary>Gets or sets the day the case was closed.</summary>
    public DateOnly? ClosedOn { get; set; }

    /// <summary>Gets or sets the notes.</summary>
    public string? Notes { get; set; }

    /// <summary>Gets a value indicating whether the case is resolved or written off.</summary>
    public bool IsClosed => CreditCaseStatuses.IsClosed(Status);

    /// <inheritdoc/>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;
}
