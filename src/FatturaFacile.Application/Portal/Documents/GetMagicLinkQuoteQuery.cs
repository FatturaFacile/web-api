// <copyright file="GetMagicLinkQuoteQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.Portal.Documents;

/// <summary>
/// Gets a quote via a customer portal magic-link token.
/// </summary>
/// <param name="Token">The magic-link token.</param>
/// <param name="IpAddress">The client IP address.</param>
/// <param name="UserAgent">The client user agent.</param>
public sealed record GetMagicLinkQuoteQuery(
    string Token,
    string? IpAddress = null,
    string? UserAgent = null) : IRequest<PortalQuoteDto>;
