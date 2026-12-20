// <copyright file="PrintRenderData.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.PrintDesigner;

/// <summary>The data a template is rendered with: the scalar values by data path and the lines of the document.</summary>
/// <param name="Values">The text of every data path (Document.Number), without braces.</param>
/// <param name="Lines">The lines of the document, each one the text of the Line.* paths.</param>
/// <param name="Language">The language of the document: it, de, fr or en.</param>
public sealed record PrintRenderData(
    IReadOnlyDictionary<string, string> Values,
    IReadOnlyList<IReadOnlyDictionary<string, string>> Lines,
    string Language)
{
    /// <summary>Gets the pictures of the letterhead by data path (Brand.Logo).</summary>
    public IReadOnlyDictionary<string, PrintImage> Images { get; init; } = new Dictionary<string, PrintImage>(StringComparer.Ordinal);

    /// <summary>Gets the Swiss QR-bill of the document, when it has one.</summary>
    public PrintQrBillData? QrBill { get; init; }

    /// <summary>Gets the files embedded in a PDF (the FatturaPA XML).</summary>
    public IReadOnlyList<PrintAttachment> Attachments { get; init; } = [];
}
