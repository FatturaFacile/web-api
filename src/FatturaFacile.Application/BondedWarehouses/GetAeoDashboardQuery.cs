// <copyright file="GetAeoDashboardQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.BondedWarehouses;

/// <summary>
/// The AEO compliance dashboard.
/// </summary>
public sealed record GetAeoDashboardQuery : IRequest<AeoDashboardDto>;
