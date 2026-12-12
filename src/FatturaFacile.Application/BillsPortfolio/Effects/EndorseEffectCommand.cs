// <copyright file="EndorseEffectCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.BillsPortfolio.Common;
using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.BillsPortfolio.Effects;

/// <summary>Endorses a receivable effect to a supplier.</summary>
public sealed record EndorseEffectCommand : ICommand<EffectDto>, ITransactionalRequest
{
    /// <summary>Gets the effect.</summary>
    public Guid Id { get; init; }

    /// <summary>Gets the supplier.</summary>
    public Optional<Guid?> SupplierId { get; init; }

    /// <summary>Gets the day of the endorsement (today by default).</summary>
    public Optional<DateOnly?> EndorsedAt { get; init; }

    /// <summary>Gets the supplier open items the effect offsets.</summary>
    public Optional<IReadOnlyList<EffectAllocationInput>?> Allocations { get; init; }

    /// <summary>Gets the notes.</summary>
    public Optional<string?> Notes { get; init; }
}
