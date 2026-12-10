// <copyright file="PricingRequest.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Pricing.Resolution;

/// <summary>
/// A cart to price.
/// </summary>
/// <param name="CustomerId">The customer, or <see langword="null"/>.</param>
/// <param name="CustomerPriceListId">The price list assigned to the customer.</param>
/// <param name="Currency">The currency (upper case).</param>
/// <param name="Channel">The sales channel.</param>
/// <param name="Date">The day the prices are valid on.</param>
/// <param name="Lines">The lines.</param>
/// <param name="DocumentPriceListId">The price list of the document, or <see langword="null"/>.</param>
public sealed record PricingRequest(
    Guid? CustomerId,
    Guid? CustomerPriceListId,
    string Currency,
    string Channel,
    DateOnly Date,
    IReadOnlyList<PricingLine> Lines,
    Guid? DocumentPriceListId);
