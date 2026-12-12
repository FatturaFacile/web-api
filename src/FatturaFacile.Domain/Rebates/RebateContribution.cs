// <copyright file="RebateContribution.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Catalog;
using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.Rebates;

/// <summary>
/// A marketing, co-marketing or catalogue listing contribution the supplier owes on a date, independent from the volume, table
/// "rebate_contributions" (Laravel "RebateContribution").
/// </summary>
public sealed class RebateContribution : BaseEnterpriseEntity, ITenantEntity, ICompanyEntity
{
    /// <summary>The longest description.</summary>
    public const int DescriptionMaxLength = 200;

    /// <summary>
    /// Initializes a new instance of the <see cref="RebateContribution"/> class, planned.
    /// </summary>
    /// <param name="agreementId">The agreement.</param>
    /// <param name="kind">The kind, see <see cref="RebateContributionKinds"/>.</param>
    /// <param name="description">The description.</param>
    /// <param name="amount">The amount.</param>
    /// <param name="dueOn">The due date.</param>
    public RebateContribution(Guid agreementId, string kind, string description, decimal amount, DateOnly dueOn)
    {
        AgreementId = agreementId;
        Kind = string.Empty;
        Description = string.Empty;
        Status = RebateContributionStatuses.Planned;
        Change(kind, description, amount, dueOn);
    }

    /// <summary>Initializes a new instance of the <see cref="RebateContribution"/> class for the persistence layer.</summary>
    private RebateContribution()
    {
        Kind = RebateContributionKinds.Marketing;
        Description = string.Empty;
        Status = RebateContributionStatuses.Planned;
    }

    /// <inheritdoc/>
    public Guid? TenantId { get; private set; }

    /// <inheritdoc/>
    public Guid? CompanyId { get; private set; }

    /// <summary>Gets the agreement.</summary>
    public Guid AgreementId { get; }

    /// <summary>Gets the kind.</summary>
    public string Kind { get; private set; }

    /// <summary>Gets the description.</summary>
    public string Description { get; private set; }

    /// <summary>Gets the amount.</summary>
    public decimal Amount { get; private set; }

    /// <summary>Gets the due date.</summary>
    public DateOnly DueOn { get; private set; }

    /// <summary>Gets the status.</summary>
    public string Status { get; private set; }

    /// <summary>Gets the accrual that booked the contribution.</summary>
    public Guid? AccrualId { get; private set; }

    /// <summary>Gets a value indicating whether the contribution can still change.</summary>
    public bool IsPlanned => string.Equals(Status, RebateContributionStatuses.Planned, StringComparison.Ordinal);

    /// <inheritdoc/>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;

    /// <inheritdoc/>
    public void AssignCompany(Guid? companyId) => CompanyId = companyId;

    /// <summary>Books the contribution in an accrual: it is due and no longer changes.</summary>
    /// <param name="accrualId">The accrual.</param>
    public void Accrue(Guid accrualId)
    {
        Status = RebateContributionStatuses.Accrued;
        AccrualId = accrualId;
    }

    /// <summary>Plans the contribution again after the reversal of the accrual that booked it.</summary>
    public void Release()
    {
        Status = RebateContributionStatuses.Planned;
        AccrualId = null;
    }

    /// <summary>Settles the contribution with the accrual that booked it.</summary>
    public void Settle() => Status = RebateContributionStatuses.Settled;

    /// <summary>Changes the kind, the description, the amount and the due date.</summary>
    /// <param name="kind">The kind.</param>
    /// <param name="description">The description.</param>
    /// <param name="amount">The amount.</param>
    /// <param name="dueOn">The due date.</param>
    /// <exception cref="ArgumentOutOfRangeException">The kind is unknown.</exception>
    public void Change(string kind, string description, decimal amount, DateOnly dueOn)
    {
        Kind = RebateContributionKinds.All.Contains(kind, StringComparer.Ordinal) ? kind : throw new ArgumentOutOfRangeException(nameof(kind), kind, "Unknown contribution kind.");
        Description = CatalogText.Required(description, DescriptionMaxLength, nameof(description));
        Amount = Math.Round(amount, 2, MidpointRounding.AwayFromZero);
        DueOn = dueOn;
    }
}
