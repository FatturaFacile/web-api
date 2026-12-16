// <copyright file="LeaseContractDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.LeaseAccounting.Contracts;

/// <summary>A lease; amounts have two decimals and rates six, as text.</summary>
public sealed record LeaseContractDto
{
    /// <summary>Gets the identifier.</summary>
    public Guid Id { get; init; }

    /// <summary>Gets the number.</summary>
    public string Number { get; init; } = string.Empty;

    /// <summary>Gets the title.</summary>
    public string Title { get; init; } = string.Empty;

    /// <summary>Gets the lessor.</summary>
    public string LessorName { get; init; } = string.Empty;

    /// <summary>Gets the lessor contact.</summary>
    public Guid? LessorContactId { get; init; }

    /// <summary>Gets the asset class.</summary>
    public string AssetClass { get; init; } = string.Empty;

    /// <summary>Gets the asset description.</summary>
    public string? AssetDescription { get; init; }

    /// <summary>Gets the fixed asset.</summary>
    public Guid? FixedAssetId { get; init; }

    /// <summary>Gets the accounting standard.</summary>
    public string AccountingStandard { get; init; } = string.Empty;

    /// <summary>Gets the currency.</summary>
    public string Currency { get; init; } = string.Empty;

    /// <summary>Gets the commencement date.</summary>
    public DateOnly CommencementDate { get; init; }

    /// <summary>Gets the term in months.</summary>
    public int TermMonths { get; init; }

    /// <summary>Gets the payment amount.</summary>
    public string PaymentAmount { get; init; } = "0.00";

    /// <summary>Gets the payment frequency.</summary>
    public string PaymentFrequency { get; init; } = string.Empty;

    /// <summary>Gets the payment timing.</summary>
    public string PaymentTiming { get; init; } = string.Empty;

    /// <summary>Gets the escalation type.</summary>
    public string EscalationType { get; init; } = string.Empty;

    /// <summary>Gets the escalation rate.</summary>
    public string EscalationRatePercent { get; init; } = "0.000000";

    /// <summary>Gets the incremental borrowing rate.</summary>
    public string IncrementalBorrowingRatePercent { get; init; } = "0.000000";

    /// <summary>Gets the initial direct costs.</summary>
    public string InitialDirectCosts { get; init; } = "0.00";

    /// <summary>Gets the incentives received.</summary>
    public string IncentivesReceived { get; init; } = "0.00";

    /// <summary>Gets the purchase option price.</summary>
    public string? PurchaseOptionPrice { get; init; }

    /// <summary>Gets or initializes a value indicating whether the purchase option is reasonably certain.</summary>
    public bool PurchaseOptionReasonablyCertain { get; init; }

    /// <summary>Gets the extension months.</summary>
    public int? ExtensionMonths { get; init; }

    /// <summary>Gets or initializes a value indicating whether the extension is reasonably certain.</summary>
    public bool ExtensionReasonablyCertain { get; init; }

    /// <summary>Gets the useful life in months.</summary>
    public int? UsefulLifeMonths { get; init; }

    /// <summary>Gets the exemption.</summary>
    public string Exemption { get; init; } = string.Empty;

    /// <summary>Gets the value of the asset when new.</summary>
    public string? UnderlyingAssetValue { get; init; }

    /// <summary>Gets the right-of-use account.</summary>
    public Guid? RouAssetAccountId { get; init; }

    /// <summary>Gets the accumulated depreciation account.</summary>
    public Guid? AccumulatedDepreciationAccountId { get; init; }

    /// <summary>Gets the liability account.</summary>
    public Guid? LeaseLiabilityAccountId { get; init; }

    /// <summary>Gets the interest expense account.</summary>
    public Guid? InterestExpenseAccountId { get; init; }

    /// <summary>Gets the depreciation expense account.</summary>
    public Guid? DepreciationExpenseAccountId { get; init; }

    /// <summary>Gets the status.</summary>
    public string Status { get; init; } = string.Empty;

    /// <summary>Gets the version in force.</summary>
    public int CurrentVersionNumber { get; init; }

    /// <summary>Gets the term including a certain extension.</summary>
    public int EffectiveTermMonths { get; init; }

    /// <summary>Gets when the lease was activated.</summary>
    public DateTime? ActivatedAt { get; init; }

    /// <summary>Gets when the draft was cancelled.</summary>
    public DateTime? CancelledAt { get; init; }

    /// <summary>Gets the cancellation reason.</summary>
    public string? CancellationReason { get; init; }

    /// <summary>Gets the notes.</summary>
    public string? Notes { get; init; }

    /// <summary>Gets the creation instant.</summary>
    public DateTime? CreatedAt { get; init; }

    /// <summary>Gets the last change.</summary>
    public DateTime? UpdatedAt { get; init; }

    /// <summary>Gets the schedule versions, when they were loaded.</summary>
    public IReadOnlyList<LeaseVersionDto>? Versions { get; init; }
}
