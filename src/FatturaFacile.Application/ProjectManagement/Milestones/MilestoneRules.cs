// <copyright file="MilestoneRules.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.RecurringContracts.Common;
using FluentValidation.Results;

namespace FatturaFacile.Application.ProjectManagement.Milestones;

/// <summary>The validation of the fields of a milestone.</summary>
public static class MilestoneRules
{
    /// <summary>Checks the fields shared by creation and change.</summary>
    /// <param name="failures">The failures.</param>
    /// <param name="fields">The fields.</param>
    /// <param name="creating">Whether the milestone is being created.</param>
    public static void Check(ICollection<ValidationFailure> failures, MilestoneFields fields, bool creating)
    {
        ArgumentNullException.ThrowIfNull(fields);
        var required = creating ? Presence.Required : Presence.RequiredWhenSent;
        ContractRules.Text(failures, "name", fields.Name, required, 150);
        _ = ContractRules.Filled(failures, "milestone_date", fields.MilestoneDate, required);
        ContractRules.Amount(failures, "billing_amount", fields.BillingAmount, Presence.Optional, 0m, 999_999_999_999m);
        ContractRules.Amount(failures, "billing_percentage", fields.BillingPercentage, Presence.Optional, 0m, 100m);
    }
}
