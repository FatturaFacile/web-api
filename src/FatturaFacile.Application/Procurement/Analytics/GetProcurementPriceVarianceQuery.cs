// <copyright file="GetProcurementPriceVarianceQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;
using FatturaFacile.Application.Procurement.Common;

namespace FatturaFacile.Application.Procurement.Analytics;

/// <summary>
/// Compares the ordered prices of a period with the list prices ("GET /procurement/analytics/price-variance").
/// </summary>
/// <param name="Input">The period of the request.</param>
public sealed record GetProcurementPriceVarianceQuery(ProcurementPeriodInput Input) : IQuery<IReadOnlyList<PriceVarianceRowDto>>;
