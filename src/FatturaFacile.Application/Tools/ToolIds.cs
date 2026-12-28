// <copyright file="ToolIds.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Tools;

/// <summary>The identifiers of the utilities of the "Tools" section; they match the routes of the web application.</summary>
public static class ToolIds
{
    /// <summary>The VAT calculator.</summary>
    public const string VatCalculator = "vat-calculator";

    /// <summary>The margin and markup calculator.</summary>
    public const string MarginCalculator = "margin-calculator";

    /// <summary>The business letter.</summary>
    public const string CommercialLetter = "commercial-letter";

    /// <summary>The vCard QR business card.</summary>
    public const string VcardQr = "vcard-qr";

    /// <summary>The generic QR code generator.</summary>
    public const string QrGenerator = "qr-generator";

    /// <summary>The worked hours calculator.</summary>
    public const string WorkingHours = "working-hours";

    /// <summary>The CAMT bank statement viewer.</summary>
    public const string CamtStatement = "camt-statement";

    /// <summary>The Swiss QR invoice.</summary>
    public const string QrInvoice = "qr-invoice";

    /// <summary>The PDF editor.</summary>
    public const string PdfEditor = "pdf-editor";

    /// <summary>The Swiss QR payment slip.</summary>
    public const string QrPaymentSlip = "qr-payment-slip";

    /// <summary>The quote.</summary>
    public const string Quote = "quote";

    /// <summary>The mail merge.</summary>
    public const string MailMerge = "mail-merge";

    /// <summary>The net salary calculator.</summary>
    public const string NetSalary = "net-salary";

    /// <summary>The employer cost calculator.</summary>
    public const string EmployerCost = "employer-cost";

    /// <summary>The cross-border telework calculator.</summary>
    public const string Telework = "telework";

    /// <summary>
    /// Gets the tools that keep drafts. The statement viewer and the PDF editor work on files that are never stored, and
    /// the mail merge keeps its data in the communication campaigns.
    /// </summary>
    public static IReadOnlySet<string> WithDocuments { get; } = new HashSet<string>(StringComparer.Ordinal)
    {
        VatCalculator,
        MarginCalculator,
        CommercialLetter,
        VcardQr,
        QrGenerator,
        WorkingHours,
        QrInvoice,
        QrPaymentSlip,
        Quote,
        NetSalary,
        EmployerCost,
        Telework,
    };
}
