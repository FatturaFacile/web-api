// <copyright file="RetrieveCustomsAssessmentsCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FluentValidation;

namespace FatturaFacile.Application.Customs.Assessments;

/// <summary>Validates <see cref="RetrieveCustomsAssessmentsCommand"/>.</summary>
public sealed class RetrieveCustomsAssessmentsCommandValidator : AbstractValidator<RetrieveCustomsAssessmentsCommand>
{
    /// <summary>Initializes a new instance of the <see cref="RetrieveCustomsAssessmentsCommandValidator"/> class.</summary>
    public RetrieveCustomsAssessmentsCommandValidator()
    {
        _ = RuleFor(c => c).Custom((command, context) =>
        {
            if (command.DateFrom.Value is null)
            {
                CustomsChecks.Required(context, "date_from");
            }

            if (command.DateTo.Value is null)
            {
                CustomsChecks.Required(context, "date_to");
            }
            else if (command.DateTo.Value < command.DateFrom.Value)
            {
                context.AddFailure("date_to", "The date to field must be a date after or equal to date from.");
            }
        });
    }
}
