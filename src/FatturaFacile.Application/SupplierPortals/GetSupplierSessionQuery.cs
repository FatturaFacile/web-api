// <copyright file="GetSupplierSessionQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.SupplierPortals;

/// <summary>The current session.</summary>
/// <param name="Bearer">The session token.</param>
public sealed record GetSupplierSessionQuery(string? Bearer) : IRequest<SupplierPortalSessionDto>;
