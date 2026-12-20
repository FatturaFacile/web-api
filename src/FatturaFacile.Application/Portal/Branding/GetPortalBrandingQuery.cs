// <copyright file="GetPortalBrandingQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.Portal.Branding;

/// <summary>
/// Resolves public white-label portal branding from the request host or portal slug.
/// </summary>
/// <param name="Host">The request host name.</param>
/// <param name="Slug">The optional portal slug from query or header.</param>
public sealed record GetPortalBrandingQuery(string? Host, string? Slug) : IRequest<PortalBrandingDto>;
