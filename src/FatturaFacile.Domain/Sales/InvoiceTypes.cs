// <copyright file="InvoiceTypes.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Domain.Sales;

/// <summary>
/// The types of a sales invoice ("invoices.invoice_type").
/// </summary>
public static class InvoiceTypes
{
    /// <summary>
    /// A standard invoice.
    /// </summary>
    public const string Standard = "standard";

    /// <summary>
    /// An electronic invoice for the Italian exchange system (SDI).
    /// </summary>
    public const string SdiElectronic = "sdi_electronic";

    /// <summary>
    /// An invoice with a Swiss QR-bill.
    /// </summary>
    public const string ChQrBill = "ch_qr_bill";

    /// <summary>
    /// A credit note.
    /// </summary>
    public const string CreditNote = "credit_note";

    /// <summary>
    /// A proforma: a pre-invoice that is neither numbered on the fiscal series nor issued.
    /// </summary>
    public const string Proforma = "proforma";

    /// <summary>
    /// Gets every type a request may state.
    /// </summary>
    public static IReadOnlyList<string> All { get; } = [Standard, SdiElectronic, ChQrBill, CreditNote, Proforma];

    /// <summary>
    /// Gets the number series of an invoice type: proformas and credit notes have their own, every other document the
    /// invoice series.
    /// </summary>
    /// <param name="invoiceType">The invoice type.</param>
    /// <returns>The document type of the series (see <see cref="DocumentTypes"/>).</returns>
    public static string SeriesOf(string invoiceType) => invoiceType switch
    {
        Proforma => DocumentTypes.Proforma,
        CreditNote => DocumentTypes.CreditNote,
        _ => DocumentTypes.Invoice,
    };
}
