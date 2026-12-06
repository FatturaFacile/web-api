// <copyright file="PreviewOrderPricingQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Procurement.PurchaseOrders;

/// <summary>
/// Prices one order line without saving anything: discounts, tax, base unit conversion and company currency.
/// </summary>
/// <param name="Input">The request fields.</param>
public sealed record PreviewOrderPricingQuery(PurchasePricingInput Input) : IQuery<PurchasePricingPreviewDto>;
