// <copyright file="RequestPortalLinkPayload.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Api.Portal;

/// <summary>
/// Request body for POST /api/v1/portal/auth/request-link.
/// </summary>
/// <param name="Email">The customer email address.</param>
public sealed record RequestPortalLinkPayload(string? Email);
