// <copyright file="RegisterItalianVatVentilationCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.ItalianVat.Receipts;

/// <summary>
/// Registers the ventilated takings of a day, one register line per rate.
/// </summary>
public sealed record RegisterItalianVatVentilationCommand : ICommand<ItalianVatVentilatedTakingsDto>, ITransactionalRequest, IItalianVatVentilationRequest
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
