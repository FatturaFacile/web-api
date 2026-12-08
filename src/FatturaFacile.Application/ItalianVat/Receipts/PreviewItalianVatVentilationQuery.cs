// <copyright file="PreviewItalianVatVentilationQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.ItalianVat.Receipts;

/// <summary>
/// Previews the ventilation of the takings; nothing is saved.
/// </summary>
public sealed record PreviewItalianVatVentilationQuery : IQuery<ItalianVatVentilationResult>, IItalianVatVentilationRequest
{
    /// <inheritdoc/>
    public DateOnly? EntryDate { get; init; }

    /// <inheritdoc/>
    public decimal? GrossTakings { get; init; }

    /// <inheritdoc/>
    public IReadOnlyList<ItalianVatPurchaseBasisLine>? PurchaseBasis { get; init; }

    /// <inheritdoc/>
    public Guid? SectionId { get; init; }
}
