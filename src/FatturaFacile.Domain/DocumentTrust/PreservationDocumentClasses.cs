// <copyright file="PreservationDocumentClasses.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Domain.DocumentTrust;

/// <summary>The classes of documents a preservation package can hold.</summary>
public static class PreservationDocumentClasses
{
    /// <summary>Invoices issued by the company.</summary>
    public const string SalesInvoice = "sales_invoice";

    /// <summary>Invoices received by the company.</summary>
    public const string PurchaseInvoice = "purchase_invoice";

    /// <summary>The journal book.</summary>
    public const string JournalBook = "journal_book";

    /// <summary>The payslips.</summary>
    public const string Payslip = "payslip";

    /// <summary>The VAT registers.</summary>
    public const string VatRegister = "vat_register";

    /// <summary>Documents of the document manager.</summary>
    public const string Document = "dms_document";

    /// <summary>Any other document.</summary>
    public const string Other = "other";

    /// <summary>Gets every class.</summary>
    public static IReadOnlyList<string> All { get; } = [SalesInvoice, PurchaseInvoice, JournalBook, Payslip, VatRegister, Document, Other];
}
