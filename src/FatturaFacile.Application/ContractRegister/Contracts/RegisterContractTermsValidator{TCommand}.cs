// <copyright file="RegisterContractTermsValidator{TCommand}.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using FatturaFacile.Application.Clm.Common;
using FatturaFacile.Application.Messaging;
using FatturaFacile.Application.RecurringContracts.Common;
using FatturaFacile.Domain.Procurement;
using FluentValidation;
using FluentValidation.Results;

namespace FatturaFacile.Application.ContractRegister.Contracts;

/// <summary>
/// Validates the renewal and notice terms of a contract.
/// </summary>
/// <typeparam name="TCommand">The command type.</typeparam>
public abstract class RegisterContractTermsValidator<TCommand> : AbstractValidator<TCommand>
    where TCommand : RegisterContractTerms
{
    /// <summary>
    /// Initializes a new instance of the <see cref="RegisterContractTermsValidator{TCommand}"/> class.
    /// </summary>
    /// <param name="booleanPresence">Whether a null "auto_renew" and "alert_days_before" is refused when sent: they are not nullable on the change of terms.</param>
    protected RegisterContractTermsValidator(Presence booleanPresence)
    {
        this.Check((command, failures) =>
        {
            _ = ContractRules.Filled(failures, "auto_renew", command.AutoRenew, booleanPresence);
            Whole(failures, "notice_period_days", command.NoticePeriodDays, Presence.Optional, 0, SupplierContract.MaxTermDays);
            Whole(failures, "renewal_term_months", command.RenewalTermMonths, Presence.Optional, 1, SupplierContract.MaxRenewalTermMonths);
            Whole(failures, "alert_days_before", command.AlertDaysBefore, booleanPresence, 0, SupplierContract.MaxTermDays);
        });
    }

    private static void Whole(ICollection<ValidationFailure> failures, string field, Optional<int?> value, Presence presence, int min, int max)
    {
        if (!ContractRules.Filled(failures, field, value, presence))
        {
            return;
        }

        var number = value.Value!.Value;
        if (number < min)
        {
            ContractRules.Add(failures, field, $"The {ContractRules.Label(field)} field must be at least {min.ToString(CultureInfo.InvariantCulture)}.");
        }
        else if (number > max)
        {
            ContractRules.Add(failures, field, $"The {ContractRules.Label(field)} field must not be greater than {max.ToString(CultureInfo.InvariantCulture)}.");
        }
    }
}
