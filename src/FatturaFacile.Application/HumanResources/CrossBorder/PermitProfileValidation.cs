// <copyright file="PermitProfileValidation.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.RecurringContracts.Common;
using FatturaFacile.Domain.HumanResources;
using FluentValidation.Results;

namespace FatturaFacile.Application.HumanResources.CrossBorder;

/// <summary>Field rules of a permit profile.</summary>
public static class PermitProfileValidation
{
    /// <summary>Checks the sent fields.</summary>
    /// <param name="failures">The failures.</param>
    /// <param name="command">The command.</param>
    public static void Check(ICollection<ValidationFailure> failures, SavePermitProfileCommand command)
    {
        ArgumentNullException.ThrowIfNull(failures);
        ArgumentNullException.ThrowIfNull(command);
        ContractRules.OneOf(failures, "permit_type", command.PermitType, Presence.RequiredWhenSent, WorkPermitTypes.All);
        ContractRules.OneOf(failures, "cross_border_regime", command.CrossBorderRegime, Presence.Optional, CrossBorderRegimes.All);
        ContractRules.Text(failures, "permit_number", command.PermitNumber, Presence.Optional, 60);
        ContractRules.Text(failures, "issuing_canton", command.IssuingCanton, Presence.Optional, 4);
        ContractRules.Amount(failures, "remote_work_days_cap_percent", command.RemoteWorkDaysCapPercent, Presence.Optional, 0m, 100m);
        ContractRules.Amount(failures, "remote_work_days_used_ytd", command.RemoteWorkDaysUsedYtd, Presence.Optional, 0m, 366m);
        if (command.AnnualWorkingDaysBaseline.Or(fallback: null) is < 1 or > 366)
        {
            ContractRules.Add(failures, "annual_working_days_baseline", "The annual working days baseline field must be between 1 and 366.");
        }

        if (command.IssueDate.Or(fallback: null) is { } issued && command.PermitExpiryDate.Or(fallback: null) is { } expiry && expiry <= issued)
        {
            ContractRules.Add(failures, "permit_expiry_date", "The permit expiry date field must be a date after issue date.");
        }
    }
}
