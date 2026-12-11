// <copyright file="UpdateRebateAgreementCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;
using FatturaFacile.Application.Rebates.Common;

namespace FatturaFacile.Application.Rebates.Agreements;

/// <summary>
/// Changes a rebate agreement ("PUT /api/v1/rebates/agreements/{id}"): a draft is freely editable (the tiers are replaced as a whole
/// when sent); once active only the name, the notes, the end date, the accrual frequency and the accounts can change. A field that is
/// not sent stays as it is.
/// </summary>
/// <param name="AgreementId">The agreement.</param>
public sealed record UpdateRebateAgreementCommand(Guid AgreementId) : ICommand<RebateAgreementDto>, ITransactionalRequest, IRebateAgreementBody
{
    /// <summary>Gets the code.</summary>
    public Optional<string?> Code { get; init; }

    /// <summary>Gets the name.</summary>
    public Optional<string?> Name { get; init; }

    /// <summary>Gets who owes the rebate.</summary>
    public Optional<string?> Direction { get; init; }

    /// <summary>Gets the customer or supplier.</summary>
    public Optional<Guid?> ContactId { get; init; }

    /// <summary>Gets how the scale of tiers is applied.</summary>
    public Optional<string?> TierMode { get; init; }

    /// <summary>Gets the first day.</summary>
    public Optional<DateOnly?> StartsOn { get; init; }

    /// <summary>Gets the last day.</summary>
    public Optional<DateOnly?> EndsOn { get; init; }

    /// <summary>Gets the currency.</summary>
    public Optional<string?> Currency { get; init; }

    /// <summary>Gets the notes; null clears them.</summary>
    public Optional<string?> Notes { get; init; }

    /// <summary>Gets the kind of programme.</summary>
    public Optional<string?> RebateType { get; init; }

    /// <summary>Gets the supplier blanket contract; null clears it.</summary>
    public Optional<Guid?> SupplierContractId { get; init; }

    /// <summary>Gets the spend that unlocks the fixed bonus; null clears it.</summary>
    public Optional<decimal?> FixedBonusTarget { get; init; }

    /// <summary>Gets the fixed bonus; null clears it.</summary>
    public Optional<decimal?> FixedBonusAmount { get; init; }

    /// <summary>Gets how often the rebate is accrued.</summary>
    public Optional<string?> AccrualFrequency { get; init; }

    /// <summary>Gets the ledger account of the accrual; null clears it.</summary>
    public Optional<Guid?> AccrualAccountId { get; init; }

    /// <summary>Gets the ledger account of the income; null clears it.</summary>
    public Optional<Guid?> IncomeAccountId { get; init; }

    /// <summary>Gets the scale of tiers; it replaces the stored one as a whole.</summary>
    public Optional<IReadOnlyList<RebateTierInput>?> Tiers { get; init; }

    /// <summary>Gets the version the client read; a different stored version means someone else changed the agreement.</summary>
    public Optional<int?> Version { get; init; }
}
