// <copyright file="AsnInputValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FluentValidation;

namespace FatturaFacile.Application.SupplierPortals;

/// <summary>
/// The shape of a shipping notice. The rules that need the order and the warehouse data are checked by the handlers.
/// </summary>
public sealed class AsnInputValidator : AbstractValidator<AsnInput>
{
    private const decimal Max = 999_999_999m;

    /// <summary>Initializes a new instance of the <see cref="AsnInputValidator"/> class.</summary>
    public AsnInputValidator()
    {
        _ = RuleFor(a => a.SupplierDdtNumber).NotEmpty().MaximumLength(60);
        _ = RuleFor(a => a.ShipDate).NotNull();
        _ = RuleFor(a => a.ExpectedArrivalDate).Must((a, day) => day is null || a.ShipDate is null || day >= a.ShipDate);
        _ = RuleFor(a => a.CarrierName).MaximumLength(150);
        _ = RuleFor(a => a.TrackingNumber).MaximumLength(100);
        _ = RuleFor(a => a.PackagesCount).InclusiveBetween(1, 100_000);
        _ = RuleFor(a => a.GrossWeightKg).GreaterThan(0m).LessThanOrEqualTo(Max).PrecisionScale(18, 3, ignoreTrailingZeros: true);
        _ = RuleFor(a => a.Notes).MaximumLength(2000);
        _ = RuleFor(a => a.Lines).NotEmpty().Must(lines => lines is null || lines.Count <= 200);
        _ = RuleForEach(a => a.Lines).ChildRules(line =>
        {
            _ = line.RuleFor(l => l.PurchaseOrderLineId).NotEmpty();
            _ = line.RuleFor(l => l.QuantityShipped).NotNull().GreaterThan(0m).LessThanOrEqualTo(Max).PrecisionScale(18, 4, ignoreTrailingZeros: true);
            _ = line.RuleFor(l => l.SupplierLotNumber).MaximumLength(100);
            _ = line.RuleFor(l => l.Notes).MaximumLength(1000);
        });
        _ = RuleFor(a => a.LogisticUnits).Must(units => units is null || units.Count <= 500);
        _ = RuleForEach(a => a.LogisticUnits).ChildRules(unit =>
        {
            _ = unit.RuleFor(u => u.Sscc).NotEmpty().MaximumLength(30);
            _ = unit.RuleFor(u => u.UnitType).Must(t => string.Equals(t, "pallet", StringComparison.Ordinal) || string.Equals(t, "box", StringComparison.Ordinal));
            _ = unit.RuleFor(u => u.GrossWeightKg).GreaterThan(0m).LessThanOrEqualTo(Max).PrecisionScale(18, 3, ignoreTrailingZeros: true);
            _ = unit.RuleFor(u => u.Lines).Must(lines => lines is null || lines.Count <= 200);
            _ = unit.RuleForEach(u => u.Lines).ChildRules(packed =>
            {
                _ = packed.RuleFor(l => l.LineNumber).NotNull().GreaterThanOrEqualTo(1);
                _ = packed.RuleFor(l => l.Quantity).NotNull().GreaterThan(0m).LessThanOrEqualTo(Max).PrecisionScale(18, 4, ignoreTrailingZeros: true);
            });
        });
    }
}
