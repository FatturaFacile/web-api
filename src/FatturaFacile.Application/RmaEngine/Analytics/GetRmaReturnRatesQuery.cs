// <copyright file="GetRmaReturnRatesQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.RmaEngine.Analytics;

/// <summary>
/// Gets the return rates by product, category, vendor and reason ("GET /api/v1/rma-engine/analytics/return-rates"). The text filters are
/// checked by the validator.
/// </summary>
/// <param name="From">The first day (Y-m-d; twelve months back when missing).</param>
/// <param name="To">The last day (Y-m-d; today when missing).</param>
/// <param name="LegalEntityId">The legal entity.</param>
/// <param name="Channel">The return channel.</param>
/// <param name="SupplierId">The supplier of the goods.</param>
/// <param name="ProductId">The product.</param>
public sealed record GetRmaReturnRatesQuery(string? From, string? To, string? LegalEntityId, string? Channel, string? SupplierId, string? ProductId) : IQuery<RmaReturnRatesDto>;
