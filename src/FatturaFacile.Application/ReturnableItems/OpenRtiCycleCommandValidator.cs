// <copyright file="OpenRtiCycleCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.ReturnableItems;
using FluentValidation;

namespace FatturaFacile.Application.ReturnableItems;

/// <summary>Validates a new cycle.</summary>
public sealed class OpenRtiCycleCommandValidator : AbstractValidator<OpenRtiCycleCommand>
{
    /// <summary>Initializes a new instance of the <see cref="OpenRtiCycleCommandValidator"/> class.</summary>
    public OpenRtiCycleCommandValidator()
    {
        _ = RuleFor(c => c.Input.RtiSerializedUnitId).NotNull().OverridePropertyName("rti_serialized_unit_id");
        _ = RuleFor(c => c.Input.CycleType).NotEmpty().Must(v => RtiVocabulary.CycleTypes.Contains(v, StringComparer.Ordinal)).OverridePropertyName("cycle_type");
        _ = RuleFor(c => c.Input.PreviousHazardOrAllergen).MaximumLength(160).OverridePropertyName("previous_hazard_or_allergen");
        _ = RuleFor(c => c.Input.PerformedBy).MaximumLength(160).OverridePropertyName("performed_by");
        _ = RuleFor(c => c.Input.Notes).MaximumLength(2000).OverridePropertyName("notes");
    }
}
