// <copyright file="CalculateWorkingCapitalCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using FatturaFacile.Application.Clm.Common;
using FatturaFacile.Application.RecurringContracts.Common;
using FluentValidation;

namespace FatturaFacile.Application.Treasury.Liquidity;

/// <summary>
/// Validates <see cref="CalculateWorkingCapitalCommand"/>: the day is "yyyy-MM-dd" and the company an identifier.
/// </summary>
public sealed class CalculateWorkingCapitalCommandValidator : AbstractValidator<CalculateWorkingCapitalCommand>
{
    /// <summary>The format of the day.</summary>
    public const string DateFormat = "yyyy-MM-dd";

    /// <summary>
    /// Initializes a new instance of the <see cref="CalculateWorkingCapitalCommandValidator"/> class.
    /// </summary>
    public CalculateWorkingCapitalCommandValidator()
    {
        this.Check((command, failures) =>
        {
            if (!string.IsNullOrEmpty(command.MetricDate) && !DateOnly.TryParseExact(command.MetricDate, DateFormat, CultureInfo.InvariantCulture, DateTimeStyles.None, out _))
            {
                ContractRules.Add(failures, "metric_date", $"The metric date field must match the format {DateFormat}.");
            }

            if (!string.IsNullOrEmpty(command.CompanyId) && !Guid.TryParse(command.CompanyId, out _))
            {
                ContractRules.Add(failures, "company_id", "The company id field must be a valid UUID.");
            }
        });
    }
}
