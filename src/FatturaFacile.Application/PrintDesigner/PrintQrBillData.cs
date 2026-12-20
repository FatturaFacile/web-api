// <copyright file="PrintQrBillData.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Strategies.Swiss;

namespace FatturaFacile.Application.PrintDesigner;

/// <summary>The Swiss QR-bill of a document: the fields printed in the payment part and the SPC 0200 payload of its QR code.</summary>
/// <param name="Request">The fields of the payment part.</param>
/// <param name="Payload">The SPC 0200 payload encoded in the QR code.</param>
public sealed record PrintQrBillData(SwissQrBillRequest Request, string Payload)
{
    /// <summary>Gets the standard texts of the payment part in the language of the document, by <see cref="PrintQrBillLabels.Keys"/>.</summary>
    public IReadOnlyDictionary<string, string> Labels { get; init; } = new Dictionary<string, string>(StringComparer.Ordinal);
}
