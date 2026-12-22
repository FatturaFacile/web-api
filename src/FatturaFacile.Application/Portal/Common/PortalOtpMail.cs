// <copyright file="PortalOtpMail.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Portal.Common;

/// <summary>
/// One-time password email for customer portal two-step sign-in.
/// </summary>
/// <param name="RecipientEmail">The customer email address.</param>
/// <param name="RecipientName">The customer display name.</param>
/// <param name="Code">The 6-digit verification code.</param>
/// <param name="ExpiresInMinutes">The code lifetime in minutes.</param>
/// <param name="CompanyName">The tenant company name.</param>
public sealed record PortalOtpMail(
    string RecipientEmail,
    string RecipientName,
    string Code,
    int ExpiresInMinutes,
    string CompanyName);
