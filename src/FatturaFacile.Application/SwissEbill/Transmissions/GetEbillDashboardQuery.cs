// <copyright file="GetEbillDashboardQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.SwissEbill.Transmissions;

/// <summary>
/// The monitoring dashboard; only the date filters apply.
/// </summary>
/// <param name="Filter">The filters.</param>
public sealed record GetEbillDashboardQuery(EbillTransmissionFilter Filter) : IRequest<EbillDashboardDto>;
