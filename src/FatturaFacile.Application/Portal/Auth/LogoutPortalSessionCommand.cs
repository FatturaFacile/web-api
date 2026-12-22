// <copyright file="LogoutPortalSessionCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.Portal.Auth;

/// <summary>
/// Revokes the active customer portal bearer session.
/// </summary>
/// <param name="BearerToken">The plaintext bearer session token.</param>
/// <param name="IpAddress">The client IP address.</param>
/// <param name="UserAgent">The client user agent.</param>
public sealed record LogoutPortalSessionCommand(
    string? BearerToken,
    string? IpAddress = null,
    string? UserAgent = null) : IRequest<Unit>;
