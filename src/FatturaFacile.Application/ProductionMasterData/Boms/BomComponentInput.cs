// <copyright file="BomComponentInput.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.ProductionMasterData.Boms;

/// <summary>A sent bill of materials line.</summary>
public sealed record BomComponentInput
{
    /// <summary>Gets the change of a revision: add, update or remove.</summary>
    public Optional<string?> Action { get; init; }

    /// <summary>Gets the item.</summary>
    public Optional<Guid?> ComponentItemId { get; init; }

    /// <summary>Gets the quantity.</summary>
    public Optional<decimal?> QuantityPer { get; init; }

    /// <summary>Gets the order.</summary>
    public Optional<int?> Sequence { get; init; }

    /// <summary>Gets the scrap.</summary>
    public Optional<decimal?> ScrapPercentage { get; init; }

    /// <summary>Gets the yield.</summary>
    public Optional<decimal?> YieldPercentage { get; init; }

    /// <summary>Gets whether the line is phantom.</summary>
    public Optional<bool?> IsPhantom { get; init; }

    /// <summary>Gets the issue method.</summary>
    public Optional<string?> IssueMethod { get; init; }

    /// <summary>Gets the operation.</summary>
    public Optional<int?> OperationSequence { get; init; }

    /// <summary>Gets the fixed scrap.</summary>
    public Optional<decimal?> FixedScrapQuantity { get; init; }

    /// <summary>Gets the substitutes.</summary>
    public Optional<IReadOnlyList<string>?> SubstituteItemIds { get; init; }

    /// <summary>Gets the notes.</summary>
    public Optional<string?> Notes { get; init; }
}
