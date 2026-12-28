// <copyright file="PlanMovementCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Beekeeping;
using FluentValidation;

namespace FatturaFacile.Application.Beekeeping;

/// <summary>
/// Validates <see cref="PlanMovementCommand"/>.
/// </summary>
public sealed class PlanMovementCommandValidator : AbstractValidator<PlanMovementCommand>
{
    /// <summary>
    /// Initializes a new instance of the <see cref="PlanMovementCommandValidator"/> class.
    /// </summary>
    public PlanMovementCommandValidator()
    {
        _ = RuleFor(x => x.Kind)
            .Must(value => BeekeepingVocabulary.MovementKinds.Contains(value, StringComparer.Ordinal))
            .OverridePropertyName("kind")
            .WithMessage("The selected kind is invalid.");
        _ = RuleFor(x => x.OriginApiaryId)
            .NotNull()
            .OverridePropertyName("origin_apiary_id")
            .WithMessage("The origin apiary id field is required.");
        _ = RuleFor(x => x.Quantity)
            .NotNull()
            .OverridePropertyName("quantity")
            .WithMessage("The quantity field is required.");
        _ = RuleFor(x => x.DepartureDate)
            .NotNull()
            .OverridePropertyName("departure_date")
            .WithMessage("The departure date field is required.");
        _ = RuleFor(x => x.TargetFlora)
            .Must(value => BeekeepingVocabulary.BotanicalOrigins.Contains(value, StringComparer.Ordinal))
            .When(x => x.TargetFlora is not null)
            .OverridePropertyName("target_flora")
            .WithMessage("The selected target flora is invalid.");
        _ = RuleFor(x => x.Subject)
            .Must(value => BeekeepingVocabulary.MovementSubjects.Contains(value, StringComparer.Ordinal))
            .When(x => x.Subject is not null)
            .OverridePropertyName("subject")
            .WithMessage("The selected subject is invalid.");
        _ = RuleFor(x => x.Quantity).InclusiveBetween(1, 2000).OverridePropertyName("quantity");
        _ = RuleFor(x => x.ReturnDate)
            .Must((x, end) => end >= x.DepartureDate)
            .When(x => x.ReturnDate is not null && x.DepartureDate is not null)
            .OverridePropertyName("return_date")
            .WithMessage("The return date field must be a date after or equal to departure date.");
        _ = RuleFor(x => x.DestinationLabel).MaximumLength(200).OverridePropertyName("destination_label");
        _ = RuleFor(x => x.DestinationRegistryCode).MaximumLength(60).OverridePropertyName("destination_registry_code");
        _ = RuleFor(x => x.Counterpart).MaximumLength(200).OverridePropertyName("counterpart");
        _ = RuleFor(x => x.VehiclePlate).MaximumLength(20).OverridePropertyName("vehicle_plate");
        _ = RuleFor(x => x.Notes).MaximumLength(2000).OverridePropertyName("notes");
    }
}
