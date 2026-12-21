// <copyright file="ApprovePortalQuotePayload.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Api.Portal;

/// <summary>
/// Request body for POST /api/v1/portal/quotes/{id}/approve and /quotes/{token}/approve.
/// </summary>
/// <param name="SignerName">The signer name.</param>
/// <param name="SignatureData">Optional base64 signature image data.</param>
/// <param name="Notes">Optional customer acceptance notes.</param>
public sealed record ApprovePortalQuotePayload(
    string? SignerName,
    string? SignatureData = null,
    string? Notes = null);
