// <copyright file="GenerateRtiUnitsCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FluentValidation;

namespace FatturaFacile.Application.ReturnableItems;

/// <summary>Validates a batch of units.</summary>
public sealed class GenerateRtiUnitsCommandValidator : AbstractValidator<GenerateRtiUnitsCommand>
{
    /// <summary>Initializes a new instance of the <see cref="GenerateRtiUnitsCommandValidator"/> class.</summary>
    public GenerateRtiUnitsCommandValidator()
    {
        _ = RuleFor(c => c.Input.RtiContainerTypeId).NotNull().OverridePropertyName("rti_container_type_id");
        _ = RuleFor(c => c.Input.Count).NotNull().InclusiveBetween(1, 500).OverridePropertyName("count");
        _ = RuleFor(c => c.Input.Prefix).MaximumLength(30).Matches("^[A-Za-z0-9._-]+$").OverridePropertyName("prefix");
        _ = RuleFor(c => c.Input.Start).InclusiveBetween(0, 99_999_999).OverridePropertyName("start");
        _ = RuleFor(c => c.Input.Padding).InclusiveBetween(1, 10).OverridePropertyName("padding");
        _ = RuleFor(c => c.Input.Notes).MaximumLength(2000).OverridePropertyName("notes");
    }
}
