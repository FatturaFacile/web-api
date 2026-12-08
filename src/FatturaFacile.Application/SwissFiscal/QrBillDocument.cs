// <copyright file="QrBillDocument.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json.Serialization;

namespace FatturaFacile.Application.SwissFiscal;

/// <summary>
/// A generated QR-bill. The payload and the code are returned so offline clients can draw the slip themselves.
/// </summary>
/// <param name="Payload">The content of the Swiss QR code.</param>
/// <param name="QrSvg">The QR code with the Swiss cross.</param>
/// <param name="ReferenceType">The reference type.</param>
public sealed record QrBillDocument(string Payload, string QrSvg, string ReferenceType)
{
    /// <summary>Gets the PDF slip, empty when only the data was asked for.</summary>
    [JsonIgnore]
    public ReadOnlyMemory<byte> Pdf { get; init; }

    /// <summary>Gets the name of the PDF file.</summary>
    [JsonIgnore]
    public string FileName { get; init; } = string.Empty;
}
