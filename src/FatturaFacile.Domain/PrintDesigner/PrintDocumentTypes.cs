// <copyright file="PrintDocumentTypes.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Domain.PrintDesigner;

/// <summary>The kinds of printed document a template is designed for.</summary>
public static class PrintDocumentTypes
{
    /// <summary>A sales invoice.</summary>
    public const string Invoice = "invoice";

    /// <summary>A quote.</summary>
    public const string Quote = "quote";

    /// <summary>A delivery note (DDT).</summary>
    public const string DeliveryNoteDdt = "delivery_note_ddt";

    /// <summary>A payment reminder.</summary>
    public const string DunningLetter = "dunning_letter";

    /// <summary>A payslip.</summary>
    public const string Payslip = "payslip";

    /// <summary>A ZPL label for a thermal printer.</summary>
    public const string ZplLabel = "zpl_label";

    /// <summary>A funeral poster.</summary>
    public const string FuneralPoster = "funeral_poster";

    /// <summary>Gets every document type.</summary>
    public static IReadOnlyList<string> All { get; } = [Invoice, Quote, DeliveryNoteDdt, DunningLetter, Payslip, ZplLabel, FuneralPoster];

    /// <summary>Tells whether the documents of a type are rendered from a stored record (the others only from the sample data).</summary>
    /// <param name="type">The document type.</param>
    /// <returns><see langword="true"/> for invoices and delivery notes.</returns>
    public static bool HasLiveSource(string type) => string.Equals(type, Invoice, StringComparison.Ordinal) || string.Equals(type, DeliveryNoteDdt, StringComparison.Ordinal);
}
