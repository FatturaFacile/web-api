// <copyright file="CloseCashRegisterCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Treasury.CashRegisters;

/// <summary>
/// Closes a day of a cash register ("POST /api/v1/treasury/cash-registers/{id}/close"): the cash counted becomes the cash of the
/// register, and the difference with the cash the books expect is posted.
/// </summary>
/// <param name="CashRegisterId">The cash register.</param>
public sealed record CloseCashRegisterCommand(Guid CashRegisterId) : ICommand<CashClosingDto>, ITransactionalRequest
{
    /// <summary>Gets the day to close, not after today.</summary>
    public Optional<DateOnly?> ClosingDate { get; init; }

    /// <summary>Gets the cash counted in the till, not negative, with at most two decimals.</summary>
    public Optional<decimal?> CountedBalance { get; init; }

    /// <summary>Gets the notes, at most 1000 characters.</summary>
    public Optional<string?> Notes { get; init; }
}
