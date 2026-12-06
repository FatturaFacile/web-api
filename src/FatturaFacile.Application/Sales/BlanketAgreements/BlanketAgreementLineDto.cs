// <copyright file="BlanketAgreementLineDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using FatturaFacile.Application.Responses;

namespace FatturaFacile.Application.Sales.BlanketAgreements;

/// <summary>
/// A line of a blanket agreement, as the API returns it (Laravel "BlanketAgreementResource"; the amounts are decimal strings).
/// </summary>
/// <param name="Id">The identifier.</param>
/// <param name="LineNumber">The position of the line (one-based).</param>
/// <param name="ProductId">The linked product.</param>
/// <param name="Description">The description.</param>
/// <param name="UnitOfMeasure">The unit of measure.</param>
/// <param name="TargetQuantity">The committed quantity.</param>
/// <param name="CalledOffQuantity">The quantity called off so far.</param>
/// <param name="DeliveredQuantity">The quantity delivered so far.</param>
/// <param name="RemainingQuantity">The quantity not called off yet, never negative.</param>
/// <param name="UnitPrice">The contract unit price.</param>
/// <param name="DiscountPercent">The discount percentage.</param>
/// <param name="TaxRate">The VAT rate percentage.</param>
/// <param name="TargetAmount">The committed amount.</param>
/// <param name="CalledOffAmount">The amount called off so far.</param>
/// <param name="DeliverySchedule">The delivery schedule, a JSON array.</param>
public sealed record BlanketAgreementLineDto(
    Guid Id,
    int LineNumber,
    Guid? ProductId,
    string Description,
    string UnitOfMeasure,
    [property: FixedScaleDecimal(4)] decimal TargetQuantity,
    [property: FixedScaleDecimal(4)] decimal CalledOffQuantity,
    [property: FixedScaleDecimal(4)] decimal DeliveredQuantity,
    [property: FixedScaleDecimal(4)] decimal RemainingQuantity,
    [property: FixedScaleDecimal(4)] decimal UnitPrice,
    [property: FixedScaleDecimal(4)] decimal DiscountPercent,
    [property: FixedScaleDecimal(4)] decimal TaxRate,
    [property: FixedScaleDecimal(4)] decimal TargetAmount,
    [property: FixedScaleDecimal(4)] decimal CalledOffAmount,
    JsonElement? DeliverySchedule);
