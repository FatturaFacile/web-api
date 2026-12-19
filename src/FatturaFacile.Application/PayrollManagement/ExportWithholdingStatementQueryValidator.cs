// <copyright file="ExportWithholdingStatementQueryValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using FatturaFacile.Application.Features.Payroll.Validators;
using FluentValidation;

namespace FatturaFacile.Application.PayrollManagement;

/// <summary>Validates <see cref="ExportWithholdingStatementQuery"/>.</summary>
public sealed class ExportWithholdingStatementQueryValidator : AbstractValidator<ExportWithholdingStatementQuery>
{
    /// <summary>Initializes a new instance of the <see cref="ExportWithholdingStatementQueryValidator"/> class.</summary>
    public ExportWithholdingStatementQueryValidator()
    {
        _ = RuleFor(q => q).Custom((query, context) =>
        {
            PayrollPeriodRules.CheckYear(query.Year, context);
            CheckPeriod(query, context);
            if (string.IsNullOrEmpty(query.Canton))
            {
                context.AddFailure("canton", "The canton field is required.");
            }
            else if (!PayrollValidation.Cantons.Contains(query.Canton, StringComparer.Ordinal))
            {
                context.AddFailure("canton", "The selected canton is invalid.");
            }
        });
    }

    private static void CheckPeriod(ExportWithholdingStatementQuery query, ValidationContext<ExportWithholdingStatementQuery> context)
    {
        if (string.IsNullOrEmpty(query.PeriodType))
        {
            context.AddFailure("period_type", "The period type field is required.");
        }
        else if (!PayrollWithholdingPeriodTypes.All.Contains(query.PeriodType, StringComparer.Ordinal))
        {
            context.AddFailure("period_type", "The selected period type is invalid.");
        }

        if (query.Period is not { } period)
        {
            context.AddFailure("period", "The period field is required.");
            return;
        }

        var maximum = PayrollWithholdingPeriodTypes.Maximum(query.PeriodType);
        if (period < 1)
        {
            context.AddFailure("period", "The period field must be at least 1.");
        }
        else if (period > maximum)
        {
            context.AddFailure("period", string.Create(CultureInfo.InvariantCulture, $"The period cannot exceed {maximum}."));
        }
    }
}
