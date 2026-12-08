// <copyright file="IItalianVatVentilationRequest.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.ItalianVat.Receipts;

/// <summary>
/// The body shared by the preview and the registration of a ventilation.
/// </summary>
public interface IItalianVatVentilationRequest
{
    /// <summary>Gets the day of the takings.</summary>
    public DateOnly? EntryDate { get; }

    /// <summary>Gets the takings, VAT included.</summary>
    public decimal? GrossTakings { get; }

    /// <summary>Gets the purchases by rate.</summary>
    public IReadOnlyList<ItalianVatPurchaseBasisLine>? PurchaseBasis { get; }

    /// <summary>Gets the receipts sectional; the first one when not given.</summary>
    public Guid? SectionId { get; }
}
