// <copyright file="CreateProcedureDossierCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using FluentValidation;
using FluentValidation.Results;

namespace FatturaFacile.Application.DigitalPreservation;

/// <summary>Checks a procedure dossier.</summary>
public sealed class CreateProcedureDossierCommandValidator : AbstractValidator<CreateProcedureDossierCommand>
{
    /// <summary>The longest title.</summary>
    public const int MaxTitleLength = 200;

    /// <summary>The longest text.</summary>
    public const int MaxTextLength = 20000;

    /// <summary>Initializes a new instance of the <see cref="CreateProcedureDossierCommandValidator"/> class.</summary>
    public CreateProcedureDossierCommandValidator()
    {
        _ = RuleFor(c => c).Custom((command, context) =>
        {
            var failures = new List<ValidationFailure>();
            Check(command.Title, "title", MaxTitleLength, failures);
            Check(command.OrganisationDescription, "organisation_description", MaxTextLength, failures);
            Check(command.Responsibilities, "responsibilities", MaxTextLength, failures);
            Check(command.ProcessDescription, "process_description", MaxTextLength, failures);
            Check(command.TechnicalDescription, "technical_description", MaxTextLength, failures);
            Check(command.SecurityMeasures, "security_measures", MaxTextLength, failures);
            Check(command.PeriodicCheckPolicy, "periodic_check_policy", MaxTextLength, failures);
            if (command.ValidFrom is null)
            {
                failures.Add(new ValidationFailure("valid_from", "The valid from field is required."));
            }

            foreach (var failure in failures)
            {
                context.AddFailure(failure);
            }
        });
    }

    private static void Check(string? value, string field, int limit, List<ValidationFailure> failures)
    {
        if (string.IsNullOrWhiteSpace(value))
        {
            failures.Add(new ValidationFailure(field, $"The {field.Replace('_', ' ')} field is required."));
        }
        else if (value.Length > limit)
        {
            failures.Add(new ValidationFailure(field, string.Create(CultureInfo.InvariantCulture, $"The {field.Replace('_', ' ')} field must not be greater than {limit} characters.")));
        }
    }
}
