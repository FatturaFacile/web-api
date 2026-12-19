// <copyright file="ValidateSalaryDeclarationQueryValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FluentValidation;

namespace FatturaFacile.Application.PayrollManagement;

/// <summary>Validates <see cref="ValidateSalaryDeclarationQuery"/>.</summary>
public sealed class ValidateSalaryDeclarationQueryValidator : AbstractValidator<ValidateSalaryDeclarationQuery>
{
    /// <summary>Initializes a new instance of the <see cref="ValidateSalaryDeclarationQueryValidator"/> class.</summary>
    public ValidateSalaryDeclarationQueryValidator()
    {
        _ = RuleFor(q => q).Custom((query, context) =>
        {
            var hasXml = !string.IsNullOrWhiteSpace(query.Xml.Value);
            if (query.Year.Value is null && !hasXml)
            {
                context.AddFailure("year", "The year field is required when xml is not present.");
                context.AddFailure("xml", "The xml field is required when year is not present.");
            }
            else if (query.Year.Value is not null)
            {
                PayrollPeriodRules.CheckYear(query.Year.Value, context);
            }

            if (!SalaryDeclarationVersions.IsValid(query.Version.Value))
            {
                context.AddFailure("version", "The selected version is invalid.");
            }
        });
    }
}
