// <copyright file="LeaseContract.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.LeaseAccounting;

/// <summary>A lease of the company as lessee (Laravel "lease_contracts").</summary>
public sealed class LeaseContract : BaseEnterpriseEntity, ITenantEntity
{
    /// <inheritdoc/>
    public Guid? TenantId { get; private set; }

    /// <summary>Gets or sets the progressive number (LS-2027-0001).</summary>
    public string Number { get; set; } = string.Empty;

    /// <summary>Gets or sets the title.</summary>
    public string Title { get; set; } = string.Empty;

    /// <summary>Gets or sets the name of the lessor.</summary>
    public string LessorName { get; set; } = string.Empty;

    /// <summary>Gets or sets the contact of the lessor.</summary>
    public Guid? LessorContactId { get; set; }

    /// <summary>Gets or sets the asset class.</summary>
    public string AssetClass { get; set; } = string.Empty;

    /// <summary>Gets or sets the description of the asset.</summary>
    public string? AssetDescription { get; set; }

    /// <summary>Gets or sets the fixed asset of the register.</summary>
    public Guid? FixedAssetId { get; set; }

    /// <summary>Gets or sets the accounting standard.</summary>
    public string AccountingStandard { get; set; } = "ifrs16";

    /// <summary>Gets or sets the currency.</summary>
    public string Currency { get; set; } = "EUR";

    /// <summary>Gets or sets the commencement date.</summary>
    public DateOnly CommencementDate { get; set; }

    /// <summary>Gets or sets the non-cancellable term in months.</summary>
    public int TermMonths { get; set; }

    /// <summary>Gets or sets the payment of one payment period.</summary>
    public decimal PaymentAmount { get; set; }

    /// <summary>Gets or sets the payment frequency.</summary>
    public string PaymentFrequency { get; set; } = "monthly";

    /// <summary>Gets or sets the payment timing.</summary>
    public string PaymentTiming { get; set; } = LeaseCatalog.Arrears;

    /// <summary>Gets or sets the escalation type.</summary>
    public string EscalationType { get; set; } = LeaseCatalog.NoEscalation;

    /// <summary>Gets or sets the annual escalation in percent.</summary>
    public decimal EscalationRatePercent { get; set; }

    /// <summary>Gets or sets the incremental borrowing rate in percent.</summary>
    public decimal IncrementalBorrowingRatePercent { get; set; }

    /// <summary>Gets or sets the initial direct costs.</summary>
    public decimal InitialDirectCosts { get; set; }

    /// <summary>Gets or sets the incentives received.</summary>
    public decimal IncentivesReceived { get; set; }

    /// <summary>Gets or sets the price of the purchase option.</summary>
    public decimal? PurchaseOptionPrice { get; set; }

    /// <summary>Gets or sets a value indicating whether the purchase option is reasonably certain to be exercised.</summary>
    public bool PurchaseOptionReasonablyCertain { get; set; }

    /// <summary>Gets or sets the months of the extension option.</summary>
    public int? ExtensionMonths { get; set; }

    /// <summary>Gets or sets a value indicating whether the extension is reasonably certain to be exercised.</summary>
    public bool ExtensionReasonablyCertain { get; set; }

    /// <summary>Gets or sets the useful life of the asset in months.</summary>
    public int? UsefulLifeMonths { get; set; }

    /// <summary>Gets or sets the recognition exemption.</summary>
    public string Exemption { get; set; } = LeaseCatalog.NoExemption;

    /// <summary>Gets or sets the value of the underlying asset when new.</summary>
    public decimal? UnderlyingAssetValue { get; set; }

    /// <summary>Gets or sets the right-of-use asset account.</summary>
    public Guid? RouAssetAccountId { get; set; }

    /// <summary>Gets or sets the accumulated depreciation account.</summary>
    public Guid? AccumulatedDepreciationAccountId { get; set; }

    /// <summary>Gets or sets the lease liability account.</summary>
    public Guid? LeaseLiabilityAccountId { get; set; }

    /// <summary>Gets or sets the interest expense account.</summary>
    public Guid? InterestExpenseAccountId { get; set; }

    /// <summary>Gets or sets the depreciation expense account.</summary>
    public Guid? DepreciationExpenseAccountId { get; set; }

    /// <summary>Gets or sets the status.</summary>
    public string Status { get; set; } = LeaseCatalog.Draft;

    /// <summary>Gets or sets the number of the schedule version in force.</summary>
    public int CurrentVersionNumber { get; set; }

    /// <summary>Gets or sets when the lease was activated.</summary>
    public DateTime? ActivatedAt { get; set; }

    /// <summary>Gets or sets who activated the lease.</summary>
    public Guid? ActivatedBy { get; set; }

    /// <summary>Gets or sets when the draft was cancelled.</summary>
    public DateTime? CancelledAt { get; set; }

    /// <summary>Gets or sets why the draft was cancelled.</summary>
    public string? CancellationReason { get; set; }

    /// <summary>Gets or sets the notes.</summary>
    public string? Notes { get; set; }

    /// <inheritdoc/>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;
}
