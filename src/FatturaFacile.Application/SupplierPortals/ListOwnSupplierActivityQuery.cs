// <copyright file="ListOwnSupplierActivityQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.SupplierPortals;

/// <summary>The activity of the signed-in supplier.</summary>
/// <param name="Bearer">The session token.</param>
public sealed record ListOwnSupplierActivityQuery(string? Bearer) : IRequest<IReadOnlyList<SupplierActivityDto>>;
