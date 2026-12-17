// <copyright file="GetQmcWorkOrderBoardQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.QualityMaintenance.WorkOrders;

/// <summary>Reads the board of the work orders: at most 500, grouped by effective status.</summary>
/// <param name="Filters">The filters.</param>
public sealed record GetQmcWorkOrderBoardQuery(QmcWorkOrderFilters Filters) : IRequest<IReadOnlyDictionary<string, IReadOnlyList<QmcWorkOrderDto>>>;
