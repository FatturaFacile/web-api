// <copyright file="GetConsignmentDashboardQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.ConsignmentStock;

/// <summary>
/// The dashboard figures.
/// </summary>
public sealed record GetConsignmentDashboardQuery : IRequest<ConsignmentDashboardDto>;
