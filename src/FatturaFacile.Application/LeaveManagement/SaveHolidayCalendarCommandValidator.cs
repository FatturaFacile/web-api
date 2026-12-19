// <copyright file="SaveHolidayCalendarCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.RegularExpressions;
using FatturaFacile.Domain.LeaveManagement;
using FluentValidation;

namespace FatturaFacile.Application.LeaveManagement;

/// <summary>Validates <see cref="SaveHolidayCalendarCommand"/>.</summary>
public sealed partial class SaveHolidayCalendarCommandValidator : AbstractValidator<SaveHolidayCalendarCommand>
{
    /// <summary>Initializes a new instance of the <see cref="SaveHolidayCalendarCommandValidator"/> class.</summary>
    public SaveHolidayCalendarCommandValidator()
    {
        _ = RuleFor(c => c).Custom((c, context) =>
        {
            LmFieldRules.Text(context, "code", c.Code, 60, required: true);
            LmFieldRules.Text(context, "name", c.Name, 160, required: true);
            LmFieldRules.OneOf(context, "country", c.Country, LmCountries.All, required: true);
            LmFieldRules.Text(context, "canton_or_province_code", c.CantonOrProvinceCode, 20, required: false);
            LmFieldRules.Text(context, "municipality_name", c.MunicipalityName, 120, required: false);
            LmFieldRules.Text(context, "municipality_patron_saint_name", c.MunicipalityPatronSaintName, 120, required: false);
            LmFieldRules.Range(context, "year", c.Year, 2000m, 2100m, required: true);
            LmFieldRules.OneOf(context, "sunday_holiday_rule", c.SundayHolidayRule, LmSundayHolidayRules.All, required: false);
            if (!string.IsNullOrEmpty(c.MunicipalityPatronSaintDate) && !MonthDay.IsMatch(c.MunicipalityPatronSaintDate))
            {
                context.AddFailure("municipality_patron_saint_date", "The municipality patron saint date field format is invalid.");
            }
        });
    }

    [GeneratedRegex("^(?:0[1-9]|1[0-2])-(?:0[1-9]|[12]\\d|3[01])$", RegexOptions.ExplicitCapture, matchTimeoutMilliseconds: 1000)]
    private static partial Regex MonthDay { get; }
}
