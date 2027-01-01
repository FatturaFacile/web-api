// <copyright file="DockBookingInputValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.DockScheduling;
using FluentValidation;

namespace FatturaFacile.Application.DockScheduling;

/// <summary>Validates the fields of an appointment.</summary>
public sealed class DockBookingInputValidator : AbstractValidator<DockBookingInput>
{
    /// <summary>Initializes a new instance of the <see cref="DockBookingInputValidator"/> class.</summary>
    public DockBookingInputValidator()
    {
        _ = RuleFor(c => c.Direction).Must(d => d == null || DockStatuses.Directions.Contains(d, StringComparer.Ordinal)).OverridePropertyName("direction");
        _ = RuleFor(c => c.ReferenceType).Must(t => t == null || DockStatuses.ReferenceTypes.Contains(t, StringComparer.Ordinal)).OverridePropertyName("reference_type");
        _ = RuleFor(c => c.ReferenceNumber).MaximumLength(80).OverridePropertyName("reference_number");
        _ = RuleFor(c => c.PalletCount).InclusiveBetween(0, 100_000).OverridePropertyName("pallet_count");
        _ = RuleFor(c => c.ParcelCount).InclusiveBetween(0, 1_000_000).OverridePropertyName("parcel_count");
        _ = RuleFor(c => c.CargoNotes).MaximumLength(2000).OverridePropertyName("cargo_notes");
        _ = RuleForEach(c => c.SpecialEquipmentNeeded).Must(DockStatuses.Equipment.Contains).OverridePropertyName("special_equipment_needed");
        _ = RuleForEach(c => c.AdrItems).Must(i => i.ProductId != Guid.Empty && i.Quantity > 0).OverridePropertyName("adr_items");
        _ = RuleFor(c => c.CarrierCompanyName).MaximumLength(160).OverridePropertyName("carrier_company_name");
        _ = RuleFor(c => c.TractorPlate).MaximumLength(20).OverridePropertyName("tractor_plate");
        _ = RuleFor(c => c.TrailerPlate).MaximumLength(20).OverridePropertyName("trailer_plate");
        _ = RuleFor(c => c.DriverName).MaximumLength(120).OverridePropertyName("driver_name");
        _ = RuleFor(c => c.DriverPhone).MaximumLength(40).OverridePropertyName("driver_phone");
        _ = RuleFor(c => c.DriverEmail).EmailAddress().MaximumLength(160).OverridePropertyName("driver_email");
        _ = RuleFor(c => c.DriverLanguage).Must(l => l == null || DockStatuses.Languages.Contains(l, StringComparer.Ordinal)).OverridePropertyName("driver_language");
    }
}
