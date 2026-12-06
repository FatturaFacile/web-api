// <copyright file="GetReceivablesDsoQueryValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using FatturaFacile.Domain.Crm;
using FatturaFacile.Domain.Receivables;
using FatturaFacile.Domain.Repositories;
using FluentValidation;

namespace FatturaFacile.Application.Sales.Receivables.Analytics;

/// <summary>
/// Validates <see cref="GetReceivablesDsoQuery"/>: the customer belongs to the tenant, the currency has three characters
/// and the period is an integer between 1 and 3660 days.
/// </summary>
public sealed class GetReceivablesDsoQueryValidator : AbstractValidator<GetReceivablesDsoQuery>
{
    /// <summary>
    /// Initializes a new instance of the <see cref="GetReceivablesDsoQueryValidator"/> class.
    /// </summary>
    /// <param name="contacts">The contacts of the tenant.</param>
    public GetReceivablesDsoQueryValidator(IRepository<Contact> contacts)
    {
        _ = RuleFor(q => q.CustomerId).ExistingCustomer(contacts);
        _ = RuleFor(q => q.Currency).ValidCurrency();
        _ = When(q => !string.IsNullOrWhiteSpace(q.PeriodDays), () =>
        {
            _ = RuleFor(q => q.PeriodDays)
                .Must(value => int.TryParse(value, NumberStyles.Integer, CultureInfo.InvariantCulture, out _))
                .WithMessage("The period days field must be an integer.")
                .OverridePropertyName("period_days");
            _ = RuleFor(q => q.PeriodDays)
                .Must(value => !int.TryParse(value, NumberStyles.Integer, CultureInfo.InvariantCulture, out var days) || days is >= 1 and <= DsoCalculator.MaxPeriodDays)
                .WithMessage($"The period days field must be between 1 and {DsoCalculator.MaxPeriodDays}.")
                .OverridePropertyName("period_days");
        });
    }
}
