// <copyright file="PrintRenderModel.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.PrintDesigner;

namespace FatturaFacile.Application.PrintDesigner;

/// <summary>A template resolved against the data of a document: the sheet and the primitives of every page.</summary>
/// <param name="Geometry">The sheet.</param>
/// <param name="Language">The language of the document.</param>
/// <param name="Pages">The primitives of every page.</param>
public sealed record PrintRenderModel(PrintPageGeometry Geometry, string Language, IReadOnlyList<IReadOnlyList<PrintPrimitive>> Pages)
{
    /// <summary>Gets the pictures the pages refer to, by data path.</summary>
    public IReadOnlyDictionary<string, PrintImage> Images { get; init; } = new Dictionary<string, PrintImage>(StringComparer.Ordinal);

    /// <summary>Gets the Swiss QR-bill, for the outputs that cannot reproduce the layout of the payment part.</summary>
    public PrintQrBillData? QrBill { get; init; }

    /// <summary>Gets the files embedded in a PDF.</summary>
    public IReadOnlyList<PrintAttachment> Attachments { get; init; } = [];
}
