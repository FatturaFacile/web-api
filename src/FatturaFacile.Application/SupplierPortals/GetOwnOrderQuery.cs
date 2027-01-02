// <copyright file="GetOwnOrderQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.SupplierPortals;

/// <summary>A purchase order of the supplier.</summary>
/// <param name="Token">The session token.</param>
/// <param name="OrderId">The order.</param>
public sealed record GetOwnOrderQuery(string? Token, Guid OrderId) : IRequest<OwnOrderDetailDto>;
