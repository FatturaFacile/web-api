// <copyright file="CreateIntragroupDividendCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Ledger.Consolidation;

/// <summary>
/// Records a dividend paid between two members of a group (Laravel "ConsolidationInputController@storeDividend").
/// </summary>
/// <param name="GroupId">The group.</param>
public sealed record CreateIntragroupDividendCommand(Guid GroupId) : ICommand<IntragroupDividendDto>, ITransactionalRequest
{
    /// <summary>
    /// Gets the member that pays.
    /// </summary>
    public Guid? PayerTenantId { get; init; }

    /// <summary>
    /// Gets the member that receives (another member than the payer).
    /// </summary>
    public Guid? ReceiverTenantId { get; init; }

    /// <summary>
    /// Gets the date of the dividend.
    /// </summary>
    public DateOnly? DividendDate { get; init; }

    /// <summary>
    /// Gets the amount, above 0 with at most four decimals.
    /// </summary>
    public decimal? Amount { get; init; }

    /// <summary>
    /// Gets the dividend income account of the receiver.
    /// </summary>
    public Guid? IncomeAccountId { get; init; }

    /// <summary>
    /// Gets the equity account of the payer.
    /// </summary>
    public Guid? EquityAccountId { get; init; }
}
