// <copyright file="CreateCashRegisterCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Treasury.CashRegisters;

/// <summary>
/// Opens a cash register ("POST /api/v1/treasury/cash-registers"): it opens active, with its cash at the opening balance.
/// </summary>
public sealed record CreateCashRegisterCommand : ICommand<CashRegisterDto>, ITransactionalRequest
{
    /// <summary>Gets the code, at most 30 characters, unique in the company.</summary>
    public Optional<string?> Code { get; init; }

    /// <summary>Gets the name, at most 150 characters.</summary>
    public Optional<string?> Name { get; init; }

    /// <summary>Gets the currency: three letters.</summary>
    public Optional<string?> Currency { get; init; }

    /// <summary>Gets the ledger account of the cash.</summary>
    public Optional<Guid?> GlAccountId { get; init; }

    /// <summary>Gets the cash the register starts with, not negative, with at most two decimals.</summary>
    public Optional<decimal?> OpeningBalance { get; init; }
}
