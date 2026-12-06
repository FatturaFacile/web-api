// <copyright file="GetSalesBoundedContextConfigQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Sales.BoundedContext.Overview;

/// <summary>
/// Gets the configuration of the sales bounded context screens ("GET /api/v1/sales-bounded-context/config").
/// </summary>
public sealed record GetSalesBoundedContextConfigQuery : IQuery<SbcConfigDto>;
