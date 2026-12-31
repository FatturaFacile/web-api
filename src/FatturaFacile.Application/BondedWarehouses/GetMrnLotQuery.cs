// <copyright file="GetMrnLotQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.BondedWarehouses;

/// <summary>
/// One lot with its discharges.
/// </summary>
/// <param name="Id">The lot.</param>
public sealed record GetMrnLotQuery(Guid Id) : IRequest<MrnLotDto>;
