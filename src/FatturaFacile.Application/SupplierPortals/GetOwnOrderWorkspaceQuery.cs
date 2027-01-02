// <copyright file="GetOwnOrderWorkspaceQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.SupplierPortals;

/// <summary>The workspace of a purchase order.</summary>
/// <param name="Token">The session token.</param>
/// <param name="OrderId">The order.</param>
public sealed record GetOwnOrderWorkspaceQuery(string? Token, Guid OrderId) : IRequest<OrderWorkspaceDto>;
