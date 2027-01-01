// <copyright file="GetOptimizationPoliciesQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.InventoryOptimization;

/// <summary>The get optimization policies query.</summary>
/// <param name="WarehouseId">The warehouse id.</param>
public sealed record GetOptimizationPoliciesQuery(Guid? WarehouseId) : IRequest<PoliciesDto>;
