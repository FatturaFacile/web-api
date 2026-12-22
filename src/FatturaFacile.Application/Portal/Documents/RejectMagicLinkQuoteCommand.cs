// <copyright file="RejectMagicLinkQuoteCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.Portal.Documents;

/// <summary>
/// Rejects a quote via a customer portal magic-link token.
/// </summary>
/// <param name="Token">The magic-link token.</param>
/// <param name="Reason">Optional rejection reason.</param>
/// <param name="IpAddress">The client IP address.</param>
/// <param name="UserAgent">The client user agent.</param>
public sealed record RejectMagicLinkQuoteCommand(
    string Token,
    string? Reason = null,
    string? IpAddress = null,
    string? UserAgent = null) : IRequest<PortalQuoteDto>;
