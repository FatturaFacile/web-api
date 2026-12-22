// <copyright file="PortalMagicLinkMail.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Portal.Common;

/// <summary>
/// Magic-link sign-in email for the customer portal.
/// </summary>
/// <param name="RecipientEmail">The customer email address.</param>
/// <param name="RecipientName">The customer display name.</param>
/// <param name="VerifyUrl">The verification URL containing the magic-link token.</param>
/// <param name="ExpiresInMinutes">The link lifetime in minutes.</param>
/// <param name="CompanyName">The tenant company name.</param>
public sealed record PortalMagicLinkMail(
    string RecipientEmail,
    string RecipientName,
    string VerifyUrl,
    int ExpiresInMinutes,
    string CompanyName);
