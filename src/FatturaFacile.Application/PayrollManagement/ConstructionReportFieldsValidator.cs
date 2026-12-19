// <copyright file="ConstructionReportFieldsValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FluentValidation;

namespace FatturaFacile.Application.PayrollManagement;

/// <summary>Validates the query string of the construction reports.</summary>
/// <typeparam name="T">The request type.</typeparam>
public abstract class ConstructionReportFieldsValidator<T> : AbstractValidator<T>
    where T : IConstructionReportRequest
{
    private const int MaximumCodeLength = 30;

    /// <summary>Initializes a new instance of the <see cref="ConstructionReportFieldsValidator{T}"/> class.</summary>
    protected ConstructionReportFieldsValidator()
    {
        _ = RuleFor(r => r.Fields).Custom((fields, context) =>
        {
            if (string.IsNullOrEmpty(fields.AgreementCode))
            {
                context.AddFailure("agreement_code", "The agreement code field is required.");
            }
            else if (fields.AgreementCode.Length > MaximumCodeLength)
            {
                context.AddFailure("agreement_code", "The agreement code field must not be greater than 30 characters.");
            }

            PayrollPeriodRules.CheckYear(fields.AccountingYear, context, "accounting_year");
        });
    }
}
