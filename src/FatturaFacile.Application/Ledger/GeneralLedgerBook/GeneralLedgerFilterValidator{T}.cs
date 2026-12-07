// <copyright file="GeneralLedgerFilterValidator{T}.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.RegularExpressions;
using FluentValidation;

namespace FatturaFacile.Application.Ledger.GeneralLedgerBook;

/// <summary>
/// Validates the filters of the general ledger listing (Laravel "GeneralLedgerRequest"): both days are required and the last is not
/// before the first, the account code is up to 20 letters, digits, dots and dashes, the source and the date format are one of the
/// known values.
/// </summary>
/// <typeparam name="T">The request type.</typeparam>
public abstract partial class GeneralLedgerFilterValidator<T> : AbstractValidator<T>
    where T : IGeneralLedgerFilter
{
    /// <summary>
    /// Initializes a new instance of the <see cref="GeneralLedgerFilterValidator{T}"/> class.
    /// </summary>
    protected GeneralLedgerFilterValidator()
    {
        _ = RuleFor(q => q.FromDate)
            .NotNull()
            .WithMessage("The from date field is required.")
            .OverridePropertyName("from_date");
        _ = RuleFor(q => q.ToDate)
            .NotNull()
            .WithMessage("The to date field is required.")
            .OverridePropertyName("to_date");
        _ = RuleFor(q => q.ToDate)
            .Must((query, to) => to >= query.FromDate)
            .When(q => q.FromDate is not null && q.ToDate is not null)
            .WithMessage("The to date field must be a date after or equal to from date.")
            .OverridePropertyName("to_date");
        _ = RuleFor(q => q.AccountCode)
            .Must(code => AccountCodePattern.IsMatch(code!))
            .When(q => q.AccountCode is not null)
            .WithMessage("The account code field format is invalid.")
            .OverridePropertyName("account_code");
        _ = RuleFor(q => q.Source)
            .Must(source => GeneralLedgerSources.Values.Contains(source!, StringComparer.Ordinal))
            .When(q => q.Source is not null)
            .WithMessage("The selected source is invalid.")
            .OverridePropertyName("source");
        _ = RuleFor(q => q.DateFormat)
            .Must(format => GeneralLedgerDateFormats.Values.Contains(format!, StringComparer.Ordinal))
            .When(q => q.DateFormat is not null)
            .WithMessage("The selected date format is invalid.")
            .OverridePropertyName("date_format");
    }

    [GeneratedRegex(@"^[A-Za-z0-9.\-]{1,20}$", RegexOptions.None, matchTimeoutMilliseconds: 1000)]
    private static partial Regex AccountCodePattern { get; }
}
