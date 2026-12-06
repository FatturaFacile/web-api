// <copyright file="GetSupplierPerformanceQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;
using FatturaFacile.Application.Procurement.Common;

namespace FatturaFacile.Application.Procurement.Performance;

/// <summary>
/// Computes the performance figures of a supplier over a period ("GET /procurement/suppliers/{id}/performance").
/// </summary>
/// <param name="SupplierId">The supplier.</param>
/// <param name="Input">The period of the request.</param>
public sealed record GetSupplierPerformanceQuery(Guid SupplierId, ProcurementPeriodInput Input) : IQuery<SupplierPerformanceDto>;
