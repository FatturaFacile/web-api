// <copyright file="GetAreaOccupancyQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.Associations.AccessAdmin;

/// <summary>Counts the people in an area.</summary>
/// <param name="AreaId">The area.</param>
public sealed record GetAreaOccupancyQuery(Guid AreaId) : IRequest<AreaOccupancyDto>;
