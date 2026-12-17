// <copyright file="GetQmcWorkOrderQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.QualityMaintenance.WorkOrders;

/// <summary>Reads a work order with its tasks and parts.</summary>
/// <param name="Id">The work order.</param>
public sealed record GetQmcWorkOrderQuery(Guid Id) : IRequest<QmcWorkOrderDto>;
