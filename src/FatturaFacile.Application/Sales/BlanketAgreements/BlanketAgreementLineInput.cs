// <copyright file="BlanketAgreementLineInput.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Sales.BlanketAgreements;

/// <summary>
/// A line of a blanket agreement request body, before validation: a missing mandatory value is reported by the validator.
/// </summary>
/// <param name="ProductId">The linked product.</param>
/// <param name="Description">The description (required, at most 255 characters).</param>
/// <param name="UnitOfMeasure">The unit of measure (at most 20 characters).</param>
/// <param name="TargetQuantity">The committed quantity (not negative; zero when omitted).</param>
/// <param name="UnitPrice">The contract unit price (required, not negative).</param>
/// <param name="DiscountPercent">The discount percentage (0 to 100; zero when omitted).</param>
/// <param name="TaxRate">The VAT rate percentage (required, 0 to 100).</param>
/// <param name="TargetAmount">The committed amount of the line (only used by a value based agreement).</param>
/// <param name="DeliverySchedule">The delivery schedule, a JSON array kept as sent.</param>
public sealed record BlanketAgreementLineInput(
    Guid? ProductId,
    string? Description,
    string? UnitOfMeasure,
    decimal? TargetQuantity,
    decimal? UnitPrice,
    decimal? DiscountPercent,
    decimal? TaxRate,
    decimal? TargetAmount,
    string? DeliverySchedule);
