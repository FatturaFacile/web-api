// <copyright file="ResolveQualityCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.GoodsReceiving.Receipts;
using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.GoodsReceiving.Quality;

/// <summary>
/// Records the outcome of the incoming inspection of a quarantined line, once for the whole line (Laravel
/// "QualityResolutionService::resolve"): approve, downgrade to another location, or reject for the supplier return.
/// </summary>
public sealed record ResolveQualityCommand : ICommand<GoodsReceiptDto>, ITransactionalRequest
{
    /// <summary>The most a quantity can be.</summary>
    public const decimal MaxQuantity = 999_999_999m;

    /// <summary>The longest notes.</summary>
    public const int NotesMaxLength = 2000;

    /// <summary>Gets the receipt.</summary>
    public required Guid Id { get; init; }

    /// <summary>Gets the line.</summary>
    public required Guid LineId { get; init; }

    /// <summary>Gets the outcome: "approve", "downgrade" or "reject_return".</summary>
    public Optional<string?> Outcome { get; init; }

    /// <summary>Gets the quantity released from quarantine; all of it when left out.</summary>
    public Optional<decimal?> Quantity { get; init; }

    /// <summary>Gets the location the downgraded goods go to.</summary>
    public Optional<Guid?> DestinationLocationId { get; init; }

    /// <summary>Gets the notes of the resolution.</summary>
    public Optional<string?> Notes { get; init; }
}
