// <copyright file="GetSupplierDashboardQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.SupplierPortals;

/// <summary>The figures of the supplier home.</summary>
/// <param name="Bearer">The supplier session token.</param>
public sealed record GetSupplierDashboardQuery(string? Bearer) : IRequest<SupplierDashboardDto>;
