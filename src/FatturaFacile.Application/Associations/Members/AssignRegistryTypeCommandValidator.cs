// <copyright file="AssignRegistryTypeCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Associations.Common;
using FluentValidation;

namespace FatturaFacile.Application.Associations.Members;

/// <summary>Validates <see cref="AssignRegistryTypeCommand"/>.</summary>
public sealed class AssignRegistryTypeCommandValidator : AbstractValidator<AssignRegistryTypeCommand>
{
    /// <summary>Initializes a new instance of the <see cref="AssignRegistryTypeCommandValidator"/> class.</summary>
    /// <param name="timeProvider">The clock.</param>
    public AssignRegistryTypeCommandValidator(TimeProvider timeProvider)
    {
        ArgumentNullException.ThrowIfNull(timeProvider);
        _ = RuleFor(x => x.Fields.RegistryTypeId).Must(value => AssociationInput.Id(value) is not null).WithMessage("A registry type is required.").OverridePropertyName("registry_type_id");
        _ = RuleFor(x => x.Fields.YearId).Must(AssociationInput.IsOptionalId).OverridePropertyName("year_id");
        _ = RuleFor(x => x.Fields.ValidFrom).Must(AssociationInput.IsOptionalDay).OverridePropertyName("valid_from");
        _ = RuleFor(x => x.Fields.ValidTo).Must(AssociationInput.IsOptionalDay).OverridePropertyName("valid_to");
        _ = RuleFor(x => x.Fields)
            .Must(f => AssociationInput.Day(f.ValidTo) is not { } to || to >= (AssociationInput.Day(f.ValidFrom) ?? DateOnly.FromDateTime(timeProvider.GetUtcNow().UtcDateTime)))
            .WithMessage("The last day cannot precede the first one.")
            .OverridePropertyName("valid_to");
        _ = RuleFor(x => x.Fields.Notes).MaximumLength(500).OverridePropertyName("notes");
    }
}
