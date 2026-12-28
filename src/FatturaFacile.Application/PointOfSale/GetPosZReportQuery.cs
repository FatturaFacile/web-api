// <copyright file="GetPosZReportQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.PointOfSale;

/// <summary>Gets a Z report.</summary>
/// <param name="Id">The report.</param>
public sealed record GetPosZReportQuery(Guid Id) : IRequest<PosZReportDto>;
