// <copyright file="GetPosXReportQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.PointOfSale;

/// <summary>Gets the X report of a shift.</summary>
/// <param name="SessionId">The shift.</param>
/// <param name="Blind">Whether to hide the expected cash.</param>
public sealed record GetPosXReportQuery(Guid SessionId, bool Blind) : IRequest<PosXReportDto>;
