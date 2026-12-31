// <copyright file="CreateProcessingActivityCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FluentValidation;

namespace FatturaFacile.Application.Associations.Privacy;

/// <summary>Validates <see cref="CreateProcessingActivityCommand"/>.</summary>
public sealed class CreateProcessingActivityCommandValidator : AbstractValidator<CreateProcessingActivityCommand>
{
    /// <summary>Initializes a new instance of the <see cref="CreateProcessingActivityCommandValidator"/> class.</summary>
    public CreateProcessingActivityCommandValidator()
    {
        _ = RuleFor(x => x.Fields).SetValidator(new ProcessingActivityFieldsValidator(creating: true)).OverridePropertyName(string.Empty);
    }
}
