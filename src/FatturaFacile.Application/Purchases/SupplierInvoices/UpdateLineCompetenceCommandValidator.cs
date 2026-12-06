// <copyright file="UpdateLineCompetenceCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FluentValidation;

namespace FatturaFacile.Application.Purchases.SupplierInvoices;

/// <summary>
/// Validates <see cref="UpdateLineCompetenceCommand"/> with the rules of Laravel "ValidatesCompetenceDates": both dates or
/// none, the end not before the start.
/// </summary>
public sealed class UpdateLineCompetenceCommandValidator : AbstractValidator<UpdateLineCompetenceCommand>
{
    /// <summary>
    /// Initializes a new instance of the <see cref="UpdateLineCompetenceCommandValidator"/> class.
    /// </summary>
    public UpdateLineCompetenceCommandValidator()
    {
        _ = RuleFor(c => c.StartDate)
            .NotNull()
            .WithMessage("The competence start date field is required when competence end date is present.")
            .When(c => c.EndDate is not null)
            .OverridePropertyName("competence_start_date");
        _ = RuleFor(c => c.EndDate)
            .NotNull()
            .WithMessage("The competence end date field is required when competence start date is present.")
            .When(c => c.StartDate is not null)
            .OverridePropertyName("competence_end_date");
        _ = RuleFor(c => c.EndDate)
            .Must((command, end) => end >= command.StartDate)
            .WithMessage("The competence end date field must be a date after or equal to competence start date.")
            .When(c => c.StartDate is not null && c.EndDate is not null)
            .OverridePropertyName("competence_end_date");
    }
}
