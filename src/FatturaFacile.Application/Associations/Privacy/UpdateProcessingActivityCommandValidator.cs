// <copyright file="UpdateProcessingActivityCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FluentValidation;

namespace FatturaFacile.Application.Associations.Privacy;

/// <summary>Validates <see cref="UpdateProcessingActivityCommand"/>.</summary>
public sealed class UpdateProcessingActivityCommandValidator : AbstractValidator<UpdateProcessingActivityCommand>
{
    /// <summary>Initializes a new instance of the <see cref="UpdateProcessingActivityCommandValidator"/> class.</summary>
    public UpdateProcessingActivityCommandValidator()
    {
        _ = RuleFor(x => x.Fields).SetValidator(new ProcessingActivityFieldsValidator(creating: false)).OverridePropertyName(string.Empty);
    }
}
