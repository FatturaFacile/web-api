// <copyright file="BuiltEbillPayload.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.SwissEbill.Payload;

/// <summary>
/// A validated payload ready to be stored and submitted.
/// </summary>
/// <param name="Xml">The XML.</param>
/// <param name="XmlSha256">The SHA-256 of the XML.</param>
/// <param name="BillerId">The Biller ID.</param>
/// <param name="RecipientId">The participant id of the recipient.</param>
/// <param name="ChannelType">The channel.</param>
/// <param name="Version">The invoice format.</param>
public sealed record BuiltEbillPayload(
    string Xml,
    string XmlSha256,
    string BillerId,
    string RecipientId,
    string ChannelType,
    string Version)
{
    /// <summary>Gets the SHA-256 of the courtesy PDF.</summary>
    public string? PdfSha256 { get; init; }

    /// <summary>Gets the size of the courtesy PDF.</summary>
    public int? PdfSizeBytes { get; init; }
}
