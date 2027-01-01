// <copyright file="PreviewConsumptionQueryValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FluentValidation;

namespace FatturaFacile.Application.ConsignmentStock;

/// <summary>
/// Validates <see cref="PreviewConsumptionQuery"/> with the rules of the declaration it previews.
/// </summary>
public sealed class PreviewConsumptionQueryValidator : AbstractValidator<PreviewConsumptionQuery>
{
    /// <summary>
    /// Initializes a new instance of the <see cref="PreviewConsumptionQueryValidator"/> class.
    /// </summary>
    public PreviewConsumptionQueryValidator()
    {
        var declaration = new DeclareConsumptionCommandValidator();
        _ = RuleFor(q => q.Declaration).Custom((command, context) =>
        {
            foreach (var failure in declaration.Validate(command).Errors)
            {
                context.AddFailure(failure);
            }
        });
    }
}
