// <copyright file="SetCastellettoCeilingCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.BillsPortfolio.Lists;

/// <summary>Sets the castelletto of a bank account.</summary>
public sealed record SetCastellettoCeilingCommand : ICommand<CastellettoDto>, ITransactionalRequest
{
    /// <summary>Gets the bank account.</summary>
    public Guid BankAccountId { get; init; }

    /// <summary>Gets the ceiling.</summary>
    public Optional<decimal?> Ceiling { get; init; }
}
