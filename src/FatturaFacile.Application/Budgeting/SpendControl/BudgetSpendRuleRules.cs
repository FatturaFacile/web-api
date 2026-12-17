// <copyright file="BudgetSpendRuleRules.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Clm.Common;
using FatturaFacile.Application.Messaging;
using FatturaFacile.Application.RecurringContracts.Common;
using FatturaFacile.Domain.Budgeting;
using FluentValidation.Results;

namespace FatturaFacile.Application.Budgeting.SpendControl;

/// <summary>Validation of the spend rule fields.</summary>
public static class BudgetSpendRuleRules
{
    /// <summary>Validates the fields.</summary>
    /// <param name="fields">The fields.</param>
    /// <param name="presence">Whether the mandatory fields must be sent.</param>
    /// <param name="failures">The failures.</param>
    public static void Validate(BudgetSpendRuleFields fields, Presence presence, ICollection<ValidationFailure> failures)
    {
        ArgumentNullException.ThrowIfNull(fields);
        ContractRules.Text(failures, "name", fields.Name, presence, 160);
        ContractRules.OneOf(failures, "mode", fields.Mode, presence, BudgetSpendModes.All);
        ContractRules.Amount(failures, "threshold_percent", fields.ThresholdPercent, presence, 0m, 1000m);
        ClmValidation.Whole(failures, "priority", fields.Priority, Presence.Optional, -100, 100);
        List(failures, "document_types", fields.DocumentTypes, presence, BudgetSourceTypes.All);
        List(failures, "stages", fields.Stages, presence, BudgetSpendStages.All);
    }

    private static void List(ICollection<ValidationFailure> failures, string field, Optional<IReadOnlyList<string>?> values, Presence presence, IReadOnlyList<string> allowed)
    {
        if (!values.HasValue && presence != Presence.Required)
        {
            return;
        }

        if (values.Value is not { Count: > 0 } items)
        {
            ContractRules.Add(failures, field, $"The {ContractRules.Label(field)} field is required.");
        }
        else if (items.Any(v => !allowed.Contains(v, StringComparer.Ordinal)))
        {
            ContractRules.Add(failures, field, $"The selected {ContractRules.Label(field)} is invalid.");
        }
    }
}
