// <copyright file="ListOwnOrdersQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.SupplierPortals;

/// <summary>The purchase orders of the supplier.</summary>
/// <param name="Token">The session token.</param>
public sealed record ListOwnOrdersQuery(string? Token) : IRequest<IReadOnlyList<OwnOrderDto>>;
