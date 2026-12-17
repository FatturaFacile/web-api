// <copyright file="GetMpsMatrixQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.MasterSchedule.Queries;

/// <summary>Reads the matrix of a horizon.</summary>
/// <param name="HorizonId">The horizon.</param>
/// <param name="WarehouseId">The warehouse filter.</param>
/// <param name="Search">The item code or name filter.</param>
public sealed record GetMpsMatrixQuery(Guid HorizonId, string? WarehouseId, string? Search) : IRequest<MpsMatrixDto>;
