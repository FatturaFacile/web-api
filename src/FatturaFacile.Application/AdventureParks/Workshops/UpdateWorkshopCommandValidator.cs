// <copyright file="UpdateWorkshopCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FluentValidation;

namespace FatturaFacile.Application.AdventureParks.Workshops;

/// <summary>
/// Validates the change of a workshop: the code cannot be changed.
/// </summary>
public sealed class UpdateWorkshopCommandValidator : WorkshopFieldsValidator<UpdateWorkshopCommand>
{
    /// <summary>
    /// Initializes a new instance of the <see cref="UpdateWorkshopCommandValidator"/> class.
    /// </summary>
    public UpdateWorkshopCommandValidator()
        : base(isCreate: false)
    {
        _ = RuleFor(c => c.Code.Value)
            .Null()
            .WithMessage("The code field is prohibited.")
            .OverridePropertyName("code");
    }
}
