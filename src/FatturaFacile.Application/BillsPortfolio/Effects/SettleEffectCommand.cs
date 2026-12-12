// <copyright file="SettleEffectCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.BillsPortfolio.Common;
using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.BillsPortfolio.Effects;

/// <summary>Collects a receivable effect or pays a payable bill.</summary>
public sealed record SettleEffectCommand : ICommand<EffectDto>, ITransactionalRequest
{
    /// <summary>Gets the effect.</summary>
    public Guid Id { get; init; }

    /// <summary>Gets the company bank account.</summary>
    public Optional<Guid?> BankAccountId { get; init; }

    /// <summary>Gets the day of the collection (today by default).</summary>
    public Optional<DateOnly?> SettledAt { get; init; }

    /// <summary>Gets the notes.</summary>
    public Optional<string?> Notes { get; init; }
}
