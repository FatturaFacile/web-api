// <copyright file="GetSrmDashboardQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;
using FatturaFacile.Application.Procurement.Common;

namespace FatturaFacile.Application.Procurement.Srm;

/// <summary>
/// Reads the SRM dashboard ("GET /procurement/srm/dashboard").
/// </summary>
/// <param name="Input">The period of the request.</param>
public sealed record GetSrmDashboardQuery(ProcurementPeriodInput Input) : IQuery<SrmDashboardDto>;
