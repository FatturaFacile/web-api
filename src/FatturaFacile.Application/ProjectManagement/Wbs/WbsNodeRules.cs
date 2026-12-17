// <copyright file="WbsNodeRules.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.RecurringContracts.Common;
using FatturaFacile.Domain.ProjectManagement;
using FluentValidation.Results;

namespace FatturaFacile.Application.ProjectManagement.Wbs;

/// <summary>The validation of the fields of a WBS node.</summary>
public static class WbsNodeRules
{
    private const decimal MaxHours = 999_999_999_999m;
    private const decimal MaxMoney = 99_999_999_999_999m;

    /// <summary>Checks the fields shared by creation and change.</summary>
    /// <param name="failures">The failures.</param>
    /// <param name="fields">The fields.</param>
    /// <param name="creating">Whether the node is being created.</param>
    public static void Check(ICollection<ValidationFailure> failures, WbsNodeFields fields, bool creating)
    {
        ArgumentNullException.ThrowIfNull(fields);
        ContractRules.Text(failures, "title", fields.Title, creating ? Presence.Required : Presence.RequiredWhenSent, 255);
        if (fields.SortOrder.Value is < 1 or > 100_000)
        {
            ContractRules.Add(failures, "sort_order", "The sort order field must be between 1 and 100000.");
        }

        ContractRules.OneOf(failures, "node_type", fields.NodeType, Presence.Optional, PrjVocabulary.WbsNodeTypes);
        ContractRules.OneOf(failures, "status", fields.Status, Presence.Optional, PrjVocabulary.WbsStatuses);
        ContractRules.Text(failures, "required_role", fields.RequiredRole, Presence.Optional, 100);
        ContractRules.Amount(failures, "planned_hours", fields.PlannedHours, Presence.Optional, 0m, MaxHours);
        ContractRules.Amount(failures, "actual_hours", fields.ActualHours, Presence.Optional, 0m, MaxHours);
        ContractRules.Amount(failures, "planned_cost", fields.PlannedCost, Presence.Optional, 0m, MaxMoney);
        ContractRules.Amount(failures, "actual_cost", fields.ActualCost, Presence.Optional, 0m, MaxMoney);
        ContractRules.Amount(failures, "planned_revenue", fields.PlannedRevenue, Presence.Optional, 0m, MaxMoney);
        ContractRules.Amount(failures, "percent_complete", fields.PercentComplete, Presence.Optional, 0m, 100m);
        ContractRules.Text(failures, "cost_center_code", fields.CostCenterCode, Presence.Optional, 50);
        ContractRules.Text(failures, "deliverable_notes", fields.DeliverableNotes, Presence.Optional, 5000);
        ContractRules.Amount(failures, "billing_amount", fields.BillingAmount, Presence.Optional, 0m, MaxMoney);
        ContractRules.Amount(failures, "billing_percent", fields.BillingPercent, Presence.Optional, 0m, 100m);
    }
}
