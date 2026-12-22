// <copyright file="VerifyPortalLinkPayload.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Api.Portal;

/// <summary>
/// Request body for POST /api/v1/portal/auth/verify.
/// </summary>
/// <param name="Token">The 64-char hex magic-link token.</param>
/// <param name="Otp">The optional 6-digit one-time password.</param>
/// <param name="AcceptPrivacy">Whether the customer accepted the privacy notice.</param>
public sealed record VerifyPortalLinkPayload(string? Token, string? Otp, bool? AcceptPrivacy);
