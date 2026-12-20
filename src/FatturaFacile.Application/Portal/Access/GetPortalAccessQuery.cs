// <copyright file="GetPortalAccessQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.Portal.Access;

/// <summary>
/// Authenticates a customer portal magic-link token and returns the dashboard summary.
/// </summary>
/// <param name="Token">The plaintext magic-link token.</param>
/// <param name="IpAddress">The client IP address.</param>
/// <param name="UserAgent">The client user agent.</param>
public sealed record GetPortalAccessQuery(
    string Token,
    string? IpAddress = null,
    string? UserAgent = null) : IRequest<PortalAccessDto>;
