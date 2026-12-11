// <copyright file="RaiseNcrCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.GoodsReceiving.Receipts;
using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.GoodsReceiving.Quality;

/// <summary>
/// Raises a supplier-defect Non-Conformity Report from a receipt line (Laravel "GoodsReceiptNcrService::raise"); one per line.
/// </summary>
public sealed record RaiseNcrCommand : ICommand<GoodsReceiptDto>, ITransactionalRequest
{
    /// <summary>The longest title.</summary>
    public const int TitleMaxLength = 190;

    /// <summary>The longest description.</summary>
    public const int DescriptionMaxLength = 4000;

    /// <summary>The most a quantity can be.</summary>
    public const decimal MaxQuantity = 999_999_999m;

    /// <summary>Gets the receipt.</summary>
    public required Guid Id { get; init; }

    /// <summary>Gets the line.</summary>
    public required Guid LineId { get; init; }

    /// <summary>Gets the severity: "minor", "major" or "critical".</summary>
    public Optional<string?> Severity { get; init; }

    /// <summary>Gets the title; the receipt number and the line number when left out.</summary>
    public Optional<string?> Title { get; init; }

    /// <summary>Gets the description.</summary>
    public Optional<string?> Description { get; init; }

    /// <summary>Gets the affected quantity; the received quantity when left out.</summary>
    public Optional<decimal?> Quantity { get; init; }
}
