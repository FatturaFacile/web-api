// <copyright file="GetOptimizationMatrixQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.InventoryOptimization;

/// <summary>The get optimization matrix query.</summary>
/// <param name="WarehouseId">The warehouse id.</param>
public sealed record GetOptimizationMatrixQuery(Guid? WarehouseId) : IRequest<MatrixDto>;
