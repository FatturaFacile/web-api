// <copyright file="GetBondedDashboardQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.BondedWarehouses;

/// <summary>
/// The guarantee, expiry, lot and AEO figures.
/// </summary>
public sealed record GetBondedDashboardQuery : IRequest<BondedDashboardDto>;
