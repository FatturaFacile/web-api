// <copyright file="EbillSubmission.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.SwissEbill.Gateways;

/// <summary>
/// An invoice payload handed to the gateway.
/// </summary>
/// <param name="IdempotencyKey">The key that makes a repeated submission return the same receipt.</param>
/// <param name="BillerId">The Biller ID.</param>
/// <param name="RecipientId">The participant id of the recipient.</param>
/// <param name="ChannelType">The channel.</param>
/// <param name="InvoiceNumber">The invoice number.</param>
/// <param name="Xml">The XML payload.</param>
/// <param name="XmlSha256">The SHA-256 of the payload.</param>
public sealed record EbillSubmission(
    string IdempotencyKey,
    string BillerId,
    string RecipientId,
    string ChannelType,
    string InvoiceNumber,
    string Xml,
    string XmlSha256);
