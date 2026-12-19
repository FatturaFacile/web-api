// <copyright file="GetSalaryDeclarationXmlQueryValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FluentValidation;

namespace FatturaFacile.Application.PayrollManagement;

/// <summary>Validates <see cref="GetSalaryDeclarationXmlQuery"/>.</summary>
public sealed class GetSalaryDeclarationXmlQueryValidator : AbstractValidator<GetSalaryDeclarationXmlQuery>
{
    /// <summary>Initializes a new instance of the <see cref="GetSalaryDeclarationXmlQueryValidator"/> class.</summary>
    public GetSalaryDeclarationXmlQueryValidator()
    {
        _ = RuleFor(q => q).Custom((query, context) =>
        {
            PayrollPeriodRules.CheckYear(query.Year, context);
            if (!SalaryDeclarationVersions.IsValid(query.Version))
            {
                context.AddFailure("version", "The selected version is invalid.");
            }
        });
    }
}
