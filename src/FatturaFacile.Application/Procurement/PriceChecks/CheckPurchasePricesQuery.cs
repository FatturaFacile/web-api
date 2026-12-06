// <copyright file="CheckPurchasePricesQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Procurement.PriceChecks;

/// <summary>
/// Compares invoice lines with a purchase order and the list prices ("POST /procurement/price-checks"). Nothing is written.
/// </summary>
/// <param name="Input">The request.</param>
public sealed record CheckPurchasePricesQuery(PriceCheckInput Input) : IQuery<PriceCheckDto>;
