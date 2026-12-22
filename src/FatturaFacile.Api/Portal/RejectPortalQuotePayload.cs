// <copyright file="RejectPortalQuotePayload.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Api.Portal;

/// <summary>
/// Request body for POST /api/v1/portal/quotes/{id}/reject and /quotes/{token}/reject.
/// </summary>
/// <param name="Reason">Optional rejection reason.</param>
public sealed record RejectPortalQuotePayload(string? Reason = null);
