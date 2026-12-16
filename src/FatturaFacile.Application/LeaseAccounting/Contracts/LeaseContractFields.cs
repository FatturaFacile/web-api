// <copyright file="LeaseContractFields.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.LeaseAccounting.Contracts;

/// <summary>The terms of a lease as sent by the caller; a field that was not sent keeps its value.</summary>
public abstract record LeaseContractFields
{
    /// <summary>Gets the title.</summary>
    public Optional<string?> Title { get; init; }

    /// <summary>Gets the name of the lessor.</summary>
    public Optional<string?> LessorName { get; init; }

    /// <summary>Gets the contact of the lessor.</summary>
    public Optional<Guid?> LessorContactId { get; init; }

    /// <summary>Gets the asset class.</summary>
    public Optional<string?> AssetClass { get; init; }

    /// <summary>Gets the description of the asset.</summary>
    public Optional<string?> AssetDescription { get; init; }

    /// <summary>Gets the fixed asset.</summary>
    public Optional<Guid?> FixedAssetId { get; init; }

    /// <summary>Gets the accounting standard.</summary>
    public Optional<string?> AccountingStandard { get; init; }

    /// <summary>Gets the currency.</summary>
    public Optional<string?> Currency { get; init; }

    /// <summary>Gets the commencement date.</summary>
    public Optional<DateOnly?> CommencementDate { get; init; }

    /// <summary>Gets the term in months.</summary>
    public Optional<int?> TermMonths { get; init; }

    /// <summary>Gets the payment of a payment period.</summary>
    public Optional<decimal?> PaymentAmount { get; init; }

    /// <summary>Gets the payment frequency.</summary>
    public Optional<string?> PaymentFrequency { get; init; }

    /// <summary>Gets the payment timing.</summary>
    public Optional<string?> PaymentTiming { get; init; }

    /// <summary>Gets the escalation type.</summary>
    public Optional<string?> EscalationType { get; init; }

    /// <summary>Gets the annual escalation in percent.</summary>
    public Optional<decimal?> EscalationRatePercent { get; init; }

    /// <summary>Gets the incremental borrowing rate in percent.</summary>
    public Optional<decimal?> IncrementalBorrowingRatePercent { get; init; }

    /// <summary>Gets the initial direct costs.</summary>
    public Optional<decimal?> InitialDirectCosts { get; init; }

    /// <summary>Gets the incentives received.</summary>
    public Optional<decimal?> IncentivesReceived { get; init; }

    /// <summary>Gets the price of the purchase option.</summary>
    public Optional<decimal?> PurchaseOptionPrice { get; init; }

    /// <summary>Gets whether the purchase option is reasonably certain.</summary>
    public Optional<bool?> PurchaseOptionReasonablyCertain { get; init; }

    /// <summary>Gets the months of the extension.</summary>
    public Optional<int?> ExtensionMonths { get; init; }

    /// <summary>Gets whether the extension is reasonably certain.</summary>
    public Optional<bool?> ExtensionReasonablyCertain { get; init; }

    /// <summary>Gets the useful life in months.</summary>
    public Optional<int?> UsefulLifeMonths { get; init; }

    /// <summary>Gets the exemption.</summary>
    public Optional<string?> Exemption { get; init; }

    /// <summary>Gets the value of the asset when new.</summary>
    public Optional<decimal?> UnderlyingAssetValue { get; init; }

    /// <summary>Gets the right-of-use account.</summary>
    public Optional<Guid?> RouAssetAccountId { get; init; }

    /// <summary>Gets the accumulated depreciation account.</summary>
    public Optional<Guid?> AccumulatedDepreciationAccountId { get; init; }

    /// <summary>Gets the lease liability account.</summary>
    public Optional<Guid?> LeaseLiabilityAccountId { get; init; }

    /// <summary>Gets the interest expense account.</summary>
    public Optional<Guid?> InterestExpenseAccountId { get; init; }

    /// <summary>Gets the depreciation expense account.</summary>
    public Optional<Guid?> DepreciationExpenseAccountId { get; init; }

    /// <summary>Gets the notes.</summary>
    public Optional<string?> Notes { get; init; }
}
