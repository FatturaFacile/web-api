// <copyright file="ItalianVatPrintLine.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.ItalianVat;

namespace FatturaFacile.Application.ItalianVat.Prints;

/// <summary>
/// The canonical line of a register row: the base of the totals, of the content hash and of the printed page.
/// </summary>
/// <param name="Protocol">The protocol number.</param>
/// <param name="Date">The date.</param>
/// <param name="DocumentNumber">The document number, empty when there is none.</param>
/// <param name="Description">The description.</param>
/// <param name="Taxable">The taxable amount.</param>
/// <param name="Rate">The rate.</param>
/// <param name="Vat">The VAT.</param>
/// <param name="DeductibleVat">The deductible VAT.</param>
public sealed record ItalianVatPrintLine(
    int Protocol,
    DateOnly Date,
    string DocumentNumber,
    string Description,
    decimal Taxable,
    decimal Rate,
    decimal Vat,
    decimal DeductibleVat)
{
    /// <summary>Gets the nature of a VAT register line, empty when VAT is charged; <see langword="null"/> for goods.</summary>
    public string? Nature { get; init; }

    /// <summary>Gets the quantity of a goods movement; <see langword="null"/> for VAT lines.</summary>
    public decimal? Quantity { get; init; }

    /// <summary>
    /// Builds the line of a VAT register row.
    /// </summary>
    /// <param name="entry">The row.</param>
    /// <returns>The line.</returns>
    public static ItalianVatPrintLine Of(ItalianVatRegisterEntry entry)
    {
        ArgumentNullException.ThrowIfNull(entry);
        return new ItalianVatPrintLine(
            entry.ProtocolNumber,
            entry.EntryDate,
            entry.DocumentNumber ?? string.Empty,
            entry.CounterpartyName ?? entry.DocumentKind,
            entry.TaxableAmount,
            entry.VatRate,
            entry.VatAmount,
            entry.DeductibleVat)
        {
            Nature = entry.VatNature ?? string.Empty,
        };
    }

    /// <summary>
    /// Builds the line of a goods movement.
    /// </summary>
    /// <param name="movement">The movement.</param>
    /// <returns>The line.</returns>
    public static ItalianVatPrintLine Of(ItalianVatGoodsMovement movement)
    {
        ArgumentNullException.ThrowIfNull(movement);
        return new ItalianVatPrintLine(
            movement.ProtocolNumber,
            movement.MovementDate,
            movement.DocumentNumber ?? string.Empty,
            movement.MovementType + " " + movement.Description,
            ItalianVatMoney.Round2(movement.Value),
            0m,
            0m,
            0m)
        {
            Quantity = movement.Quantity,
        };
    }
}
