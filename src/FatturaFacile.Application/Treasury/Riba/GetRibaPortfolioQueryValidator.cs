// <copyright file="GetRibaPortfolioQueryValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using FatturaFacile.Application.Clm.Common;
using FatturaFacile.Application.RecurringContracts.Common;
using FluentValidation;
using FluentValidation.Results;

namespace FatturaFacile.Application.Treasury.Riba;

/// <summary>
/// Validates <see cref="GetRibaPortfolioQuery"/>: the bank account is an identifier, the dates are "yyyy-MM-dd" and the last one is not
/// before the first.
/// </summary>
public sealed class GetRibaPortfolioQueryValidator : AbstractValidator<GetRibaPortfolioQuery>
{
    /// <summary>The format of a date.</summary>
    public const string DateFormat = "yyyy-MM-dd";

    /// <summary>
    /// Initializes a new instance of the <see cref="GetRibaPortfolioQueryValidator"/> class.
    /// </summary>
    public GetRibaPortfolioQueryValidator()
    {
        this.Check((query, failures) =>
        {
            if (!string.IsNullOrEmpty(query.BankAccountId) && !Guid.TryParse(query.BankAccountId, out _))
            {
                ContractRules.Add(failures, "bank_account_id", "The bank account id field must be a valid UUID.");
            }

            var from = Read(failures, "due_from", query.DueFrom);
            var to = Read(failures, "due_to", query.DueTo);
            if (from is { } start && to is { } end && end < start)
            {
                ContractRules.Add(failures, "due_to", "The due to field must be a date after or equal to due from.");
            }
        });
    }

    private static DateOnly? Read(ICollection<ValidationFailure> failures, string field, string? value)
    {
        if (string.IsNullOrEmpty(value))
        {
            return null;
        }

        if (DateOnly.TryParseExact(value, DateFormat, CultureInfo.InvariantCulture, DateTimeStyles.None, out var date))
        {
            return date;
        }

        ContractRules.Add(failures, field, $"The {ContractRules.Label(field)} field must match the format {DateFormat}.");
        return null;
    }
}
