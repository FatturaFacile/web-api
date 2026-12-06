// <copyright file="GetSupplierSrmScorecardQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;
using FatturaFacile.Application.Procurement.Common;

namespace FatturaFacile.Application.Procurement.Performance;

/// <summary>
/// Rates a supplier over a period ("GET /procurement/suppliers/{id}/srm-scorecard").
/// </summary>
/// <param name="SupplierId">The supplier.</param>
/// <param name="Input">The period of the request.</param>
public sealed record GetSupplierSrmScorecardQuery(Guid SupplierId, ProcurementPeriodInput Input) : IQuery<SrmSupplierRatingDto>;
