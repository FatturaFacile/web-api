// <copyright file="GetProcurementSpendQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;
using FatturaFacile.Application.Procurement.Common;

namespace FatturaFacile.Application.Procurement.Analytics;

/// <summary>
/// Sums the committed purchase spend of a period by supplier, category or cost centre ("GET /procurement/analytics/spend").
/// </summary>
/// <param name="Input">The period of the request.</param>
public sealed record GetProcurementSpendQuery(ProcurementPeriodInput Input) : IQuery<IReadOnlyList<SpendRowDto>>;
