// <copyright file="VerifyPortalLinkCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.Portal.Auth;

/// <summary>
/// Exchanges a single-use magic link token (and optional OTP) for an 8-hour portal bearer session.
/// </summary>
/// <param name="Token">The 64-char hex magic-link token.</param>
/// <param name="Otp">The optional 6-digit one-time password.</param>
/// <param name="AcceptPrivacy">Whether the customer accepted the privacy policy.</param>
/// <param name="IpAddress">The client IP address.</param>
/// <param name="UserAgent">The client user agent.</param>
public sealed record VerifyPortalLinkCommand(
    string? Token,
    string? Otp,
    bool AcceptPrivacy,
    string? IpAddress = null,
    string? UserAgent = null) : IRequest<PortalAuthVerifyResultDto>;
