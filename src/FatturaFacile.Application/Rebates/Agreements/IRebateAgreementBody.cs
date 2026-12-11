// <copyright file="IRebateAgreementBody.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;
using FatturaFacile.Application.Rebates.Common;

namespace FatturaFacile.Application.Rebates.Agreements;

/// <summary>
/// The fields of the form of a rebate agreement, shared by the creation and the change (Laravel "AgreementRequest").
/// </summary>
public interface IRebateAgreementBody
{
    /// <summary>Gets the code.</summary>
    public Optional<string?> Code { get; }

    /// <summary>Gets the name.</summary>
    public Optional<string?> Name { get; }

    /// <summary>Gets who owes the rebate.</summary>
    public Optional<string?> Direction { get; }

    /// <summary>Gets the customer or supplier.</summary>
    public Optional<Guid?> ContactId { get; }

    /// <summary>Gets how the scale of tiers is applied.</summary>
    public Optional<string?> TierMode { get; }

    /// <summary>Gets the first day.</summary>
    public Optional<DateOnly?> StartsOn { get; }

    /// <summary>Gets the last day.</summary>
    public Optional<DateOnly?> EndsOn { get; }

    /// <summary>Gets the currency.</summary>
    public Optional<string?> Currency { get; }

    /// <summary>Gets the notes.</summary>
    public Optional<string?> Notes { get; }

    /// <summary>Gets the kind of programme.</summary>
    public Optional<string?> RebateType { get; }

    /// <summary>Gets the supplier blanket contract.</summary>
    public Optional<Guid?> SupplierContractId { get; }

    /// <summary>Gets the spend that unlocks the fixed bonus.</summary>
    public Optional<decimal?> FixedBonusTarget { get; }

    /// <summary>Gets the fixed bonus.</summary>
    public Optional<decimal?> FixedBonusAmount { get; }

    /// <summary>Gets how often the rebate is accrued.</summary>
    public Optional<string?> AccrualFrequency { get; }

    /// <summary>Gets the ledger account of the accrual.</summary>
    public Optional<Guid?> AccrualAccountId { get; }

    /// <summary>Gets the ledger account of the income.</summary>
    public Optional<Guid?> IncomeAccountId { get; }

    /// <summary>Gets the scale of tiers; it replaces the stored one as a whole.</summary>
    public Optional<IReadOnlyList<RebateTierInput>?> Tiers { get; }
}
