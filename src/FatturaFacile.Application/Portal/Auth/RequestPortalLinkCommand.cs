// <copyright file="RequestPortalLinkCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.Portal.Auth;

/// <summary>
/// Requests a single-use 15-minute customer portal magic sign-in link for an email address.
/// </summary>
/// <param name="Email">The customer email address.</param>
/// <param name="Host">The request host name.</param>
/// <param name="Slug">The optional portal slug.</param>
/// <param name="FallbackBaseUrl">The fallback frontend base URL when no custom domain is set.</param>
public sealed record RequestPortalLinkCommand(
    string? Email,
    string? Host,
    string? Slug,
    string? FallbackBaseUrl = null) : IRequest<Unit>;
