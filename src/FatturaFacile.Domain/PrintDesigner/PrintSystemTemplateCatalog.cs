// <copyright file="PrintSystemTemplateCatalog.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.PrintDesigner.SystemTemplates;

namespace FatturaFacile.Domain.PrintDesigner;

/// <summary>The system templates every company starts from. The seeder stores them; their names are translated by key.</summary>
public static class PrintSystemTemplateCatalog
{
    /// <summary>The Swiss invoice with the QR-bill payment part.</summary>
    public const string InvoiceSwissQr = "invoice_swiss_qr";

    /// <summary>The Italian courtesy copy of the electronic invoice.</summary>
    public const string InvoiceItCourtesy = "invoice_it_courtesy";

    /// <summary>The quote.</summary>
    public const string QuoteStandard = "quote_standard";

    /// <summary>The Italian delivery note (DDT).</summary>
    public const string DeliveryNoteIt = "delivery_note_it";

    /// <summary>The payment reminder.</summary>
    public const string DunningLetter = "dunning_letter";

    /// <summary>The payslip.</summary>
    public const string PayslipStandard = "payslip_standard";

    /// <summary>The funeral poster.</summary>
    public const string FuneralPoster = "funeral_poster";

    /// <summary>The 100 x 150 mm shipping label for a ZPL printer.</summary>
    public const string ZplShippingLabel = "zpl_shipping_label_100x150";

    /// <summary>Gets the system templates, in display order.</summary>
    public static IReadOnlyList<PrintSystemTemplateDefinition> All { get; } =
    [
        SwissInvoiceTemplate.Build(),
        ItalianCourtesyInvoiceTemplate.Build(),
        QuoteTemplate.Build(),
        DeliveryNoteTemplate.Build(),
        DunningLetterTemplate.Build(),
        PayslipTemplate.Build(),
        FuneralPosterTemplate.Build(),
        ShippingLabelTemplate.Build(),
    ];
}
