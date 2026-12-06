// <copyright file="GetSalesBoundedContextOverviewQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Sales.BoundedContext.Overview;

/// <summary>
/// Gets the omnichannel pipeline overview ("GET /api/v1/sales-bounded-context/overview").
/// </summary>
public sealed record GetSalesBoundedContextOverviewQuery : IQuery<SbcOverviewDto>;
