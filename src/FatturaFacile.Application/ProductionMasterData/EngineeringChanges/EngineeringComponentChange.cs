// <copyright file="EngineeringComponentChange.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;
using FatturaFacile.Application.ProductionMasterData.Boms;

namespace FatturaFacile.Application.ProductionMasterData.EngineeringChanges;

/// <summary>A component change carried by an engineering change, as stored.</summary>
public sealed record EngineeringComponentChange
{
    /// <summary>Gets the action: add, update or remove.</summary>
    public string Action { get; init; } = string.Empty;

    /// <summary>Gets the component.</summary>
    public Guid ComponentItemId { get; init; }

    /// <summary>Gets the quantity.</summary>
    public decimal? QuantityPer { get; init; }

    /// <summary>Gets the sequence.</summary>
    public int? Sequence { get; init; }

    /// <summary>Gets the scrap percentage.</summary>
    public decimal? ScrapPercentage { get; init; }

    /// <summary>Gets the yield percentage.</summary>
    public decimal? YieldPercentage { get; init; }

    /// <summary>Gets the phantom flag.</summary>
    public bool? IsPhantom { get; init; }

    /// <summary>Gets the issue method.</summary>
    public string? IssueMethod { get; init; }

    /// <summary>Gets the routing operation.</summary>
    public int? OperationSequence { get; init; }

    /// <summary>Gets the setup waste.</summary>
    public decimal? FixedScrapQuantity { get; init; }

    /// <summary>Gets the substitute items.</summary>
    public IReadOnlyList<string>? SubstituteItemIds { get; init; }

    /// <summary>Gets the notes.</summary>
    public string? Notes { get; init; }

    /// <summary>Stores a requested line.</summary>
    /// <param name="line">The line.</param>
    /// <returns>The change.</returns>
    public static EngineeringComponentChange From(BomComponentInput line)
    {
        ArgumentNullException.ThrowIfNull(line);
        return new()
        {
            Action = line.Action.Value ?? string.Empty,
            ComponentItemId = line.ComponentItemId.Value ?? Guid.Empty,
            QuantityPer = line.QuantityPer.Value,
            Sequence = line.Sequence.Value,
            ScrapPercentage = line.ScrapPercentage.Value,
            YieldPercentage = line.YieldPercentage.Value,
            IsPhantom = line.IsPhantom.Value,
            IssueMethod = line.IssueMethod.Value,
            OperationSequence = line.OperationSequence.Value,
            FixedScrapQuantity = line.FixedScrapQuantity.Value,
            SubstituteItemIds = line.SubstituteItemIds.Value,
            Notes = line.Notes.Value,
        };
    }

    /// <summary>Restores the line; values not stored are left unchanged.</summary>
    /// <returns>The line.</returns>
    public BomComponentInput ToInput() => new()
    {
        Action = new(Action),
        ComponentItemId = new(ComponentItemId),
        QuantityPer = Of(QuantityPer),
        Sequence = Of(Sequence),
        ScrapPercentage = Of(ScrapPercentage),
        YieldPercentage = Of(YieldPercentage),
        IsPhantom = Of(IsPhantom),
        IssueMethod = IssueMethod is null ? default : new(IssueMethod),
        OperationSequence = Of(OperationSequence),
        FixedScrapQuantity = Of(FixedScrapQuantity),
        SubstituteItemIds = SubstituteItemIds is null ? default : new Optional<IReadOnlyList<string>?>(SubstituteItemIds),
        Notes = Notes is null ? default : new(Notes),
    };

    private static Optional<T?> Of<T>(T? value)
        where T : struct => value is null ? default : new(value);
}
