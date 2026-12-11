// <copyright file="CreateRebateAgreementCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;
using FatturaFacile.Application.Rebates.Common;

namespace FatturaFacile.Application.Rebates.Agreements;

/// <summary>
/// Creates a draft rebate agreement with its scale of tiers ("POST /api/v1/rebates/agreements").
/// </summary>
public sealed record CreateRebateAgreementCommand : ICommand<RebateAgreementDto>, ITransactionalRequest, IRebateAgreementBody
{
    /// <summary>Gets the code, unique in the company.</summary>
    public Optional<string?> Code { get; init; }

    /// <summary>Gets the name.</summary>
    public Optional<string?> Name { get; init; }

    /// <summary>Gets who owes the rebate ("sales" or "purchase").</summary>
    public Optional<string?> Direction { get; init; }

    /// <summary>Gets the customer or supplier.</summary>
    public Optional<Guid?> ContactId { get; init; }

    /// <summary>Gets how the scale of tiers is applied; retroactive when not sent.</summary>
    public Optional<string?> TierMode { get; init; }

    /// <summary>Gets the first day.</summary>
    public Optional<DateOnly?> StartsOn { get; init; }

    /// <summary>Gets the last day.</summary>
    public Optional<DateOnly?> EndsOn { get; init; }

    /// <summary>Gets the currency; EUR when not sent.</summary>
    public Optional<string?> Currency { get; init; }

    /// <summary>Gets the notes.</summary>
    public Optional<string?> Notes { get; init; }

    /// <summary>Gets the kind of programme; tiered volume when not sent.</summary>
    public Optional<string?> RebateType { get; init; }

    /// <summary>Gets the supplier blanket contract.</summary>
    public Optional<Guid?> SupplierContractId { get; init; }

    /// <summary>Gets the spend that unlocks the fixed bonus.</summary>
    public Optional<decimal?> FixedBonusTarget { get; init; }

    /// <summary>Gets the fixed bonus.</summary>
    public Optional<decimal?> FixedBonusAmount { get; init; }

    /// <summary>Gets how often the rebate is accrued; monthly when not sent.</summary>
    public Optional<string?> AccrualFrequency { get; init; }

    /// <summary>Gets the ledger account of the accrual.</summary>
    public Optional<Guid?> AccrualAccountId { get; init; }

    /// <summary>Gets the ledger account of the income.</summary>
    public Optional<Guid?> IncomeAccountId { get; init; }

    /// <summary>Gets the scale of tiers.</summary>
    public Optional<IReadOnlyList<RebateTierInput>?> Tiers { get; init; }
}
