// <copyright file="SettleDiscountListCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.BillsPortfolio.Lists;

/// <summary>Collects the effects of a list that fall due, or the chosen ones.</summary>
public sealed record SettleDiscountListCommand : ICommand<DiscountListDto>, ITransactionalRequest
{
    /// <summary>Gets the list.</summary>
    public Guid Id { get; init; }

    /// <summary>Gets the date of the collection, today when missing.</summary>
    public Optional<DateOnly?> SettledAt { get; init; }

    /// <summary>Gets the chosen effects.</summary>
    public Optional<IReadOnlyList<string>?> EffectIds { get; init; }
}
