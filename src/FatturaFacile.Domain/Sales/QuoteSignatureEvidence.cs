// <copyright file="QuoteSignatureEvidence.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Domain.Sales;

/// <summary>
/// The signature of a customer and the audit metadata stored on a <see cref="QuoteSignatureRequest"/>.
/// </summary>
/// <param name="SignerName">The name of the signer.</param>
/// <param name="SignerRole">The role of the signer.</param>
/// <param name="PurchaseOrderNumber">The purchase order number of the customer.</param>
/// <param name="SignatureType">The signature type, "drawn" or "typed".</param>
/// <param name="SignatureData">The base64 PNG or the typed name.</param>
/// <param name="SelectedOptionalItemIds">The optional lines taken, as a JSON array.</param>
/// <param name="IpAddress">The IP address of the customer.</param>
/// <param name="UserAgent">The user agent of the customer.</param>
/// <param name="PayloadHash">The SHA-256 of the accepted quote payload.</param>
public sealed record QuoteSignatureEvidence(
    string SignerName,
    string SignerRole,
    string? PurchaseOrderNumber,
    string SignatureType,
    string SignatureData,
    string? SelectedOptionalItemIds,
    string? IpAddress,
    string? UserAgent,
    string PayloadHash);
