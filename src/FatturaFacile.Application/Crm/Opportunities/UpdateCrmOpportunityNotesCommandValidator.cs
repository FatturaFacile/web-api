// <copyright file="UpdateCrmOpportunityNotesCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FluentValidation;

namespace FatturaFacile.Application.Crm.Opportunities;

/// <summary>Validates <see cref="UpdateCrmOpportunityNotesCommand"/>.</summary>
public sealed class UpdateCrmOpportunityNotesCommandValidator : AbstractValidator<UpdateCrmOpportunityNotesCommand>
{
    /// <summary>Initializes a new instance of the <see cref="UpdateCrmOpportunityNotesCommandValidator"/> class.</summary>
    public UpdateCrmOpportunityNotesCommandValidator()
    {
        _ = RuleFor(c => c.Notes).NotEmpty().MaximumLength(5000);
    }
}
