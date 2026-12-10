// <copyright file="QuoteSignatureRequestDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using FatturaFacile.Domain.Sales;

namespace FatturaFacile.Application.Sales.Cpq;

/// <summary>
/// A signature link of a quote with, once signed, its audit metadata (Laravel "QuoteSignatureRequestResource"). The token and
/// the signature image are never part of it.
/// </summary>
/// <param name="Id">The identifier.</param>
/// <param name="QuoteId">The quote.</param>
/// <param name="Locale">The language of the link.</param>
/// <param name="Status">The status.</param>
/// <param name="ExpiresAt">The instant the link expires.</param>
/// <param name="SignerName">The name of the signer.</param>
/// <param name="SignerRole">The role of the signer.</param>
/// <param name="PurchaseOrderNumber">The purchase order number.</param>
/// <param name="SignatureType">The signature type.</param>
/// <param name="SelectedOptionalItemIds">The optional lines the customer took.</param>
/// <param name="ChangeRequest">The changes the customer asked.</param>
/// <param name="SignedAt">The instant of the signature.</param>
/// <param name="IpAddress">The IP address of the customer.</param>
/// <param name="PayloadHash">The SHA-256 of the accepted quote payload.</param>
/// <param name="PdfHash">The SHA-256 of the signed PDF.</param>
public sealed record QuoteSignatureRequestDto(
    Guid Id,
    Guid QuoteId,
    string Locale,
    string Status,
    DateTime ExpiresAt,
    string? SignerName,
    string? SignerRole,
    string? PurchaseOrderNumber,
    string? SignatureType,
    IReadOnlyList<Guid> SelectedOptionalItemIds,
    string? ChangeRequest,
    DateTime? SignedAt,
    string? IpAddress,
    string? PayloadHash,
    string? PdfHash)
{
    /// <summary>
    /// Builds the DTO of a link.
    /// </summary>
    /// <param name="request">The link.</param>
    /// <returns>The DTO.</returns>
    public static QuoteSignatureRequestDto From(QuoteSignatureRequest request)
    {
        ArgumentNullException.ThrowIfNull(request);
        return new QuoteSignatureRequestDto(
            request.Id,
            request.QuoteId,
            request.Locale,
            request.Status,
            request.ExpiresAt,
            request.SignerName,
            request.SignerRole,
            request.PurchaseOrderNumber,
            request.SignatureType,
            ParseIds(request.SelectedOptionalItemIds),
            request.ChangeRequest,
            request.SignedAt,
            request.IpAddress,
            request.PayloadHash,
            request.PdfHash);
    }

    private static List<Guid> ParseIds(string? json) =>
        string.IsNullOrWhiteSpace(json) ? [] : JsonSerializer.Deserialize<List<Guid>>(json) ?? [];
}
