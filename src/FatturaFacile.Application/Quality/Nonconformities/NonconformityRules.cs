// <copyright file="NonconformityRules.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.RecurringContracts.Common;
using FatturaFacile.Domain.Quality;
using FluentValidation.Results;

namespace FatturaFacile.Application.Quality.Nonconformities;

/// <summary>The value rules of the non-conformity form.</summary>
public static class NonconformityRules
{
    private const decimal MaxAmount = 99_999_999_999m;

    /// <summary>Checks the fields shared by creation and change.</summary>
    /// <param name="failures">The failures.</param>
    /// <param name="body">The form.</param>
    /// <param name="creating">Whether the form raises a new record.</param>
    public static void Check(ICollection<ValidationFailure> failures, NonconformityFields body, bool creating)
    {
        ArgumentNullException.ThrowIfNull(failures);
        ArgumentNullException.ThrowIfNull(body);
        var whenSent = creating ? Presence.Optional : Presence.RequiredWhenSent;
        ContractRules.Text(failures, "title", body.Title, creating ? Presence.Required : Presence.RequiredWhenSent, 190);
        ContractRules.Text(failures, "description", body.Description, Presence.Optional, 4000);
        ContractRules.OneOf(failures, "severity", body.Severity, whenSent, QualityVocabulary.Severities);
        ContractRules.OneOf(failures, "priority", body.Priority, whenSent, QualityVocabulary.Priorities);
        ContractRules.Text(failures, "department", body.Department, Presence.Optional, 120);
        ContractRules.Text(failures, "lot_number", body.LotNumber, Presence.Optional, 80);
        ContractRules.Text(failures, "containment_action", body.ContainmentAction, Presence.Optional, 4000);
        ContractRules.OneOf(failures, "containment_type", body.ContainmentType, Presence.Optional, QualityVocabulary.ContainmentTypes);
        ContractRules.Amount(failures, "affected_quantity", body.AffectedQuantity, Presence.Optional, 0m, MaxAmount);
        ContractRules.Amount(failures, "blocked_quantity", body.BlockedQuantity, Presence.Optional, 0m, MaxAmount);
        ContractRules.Amount(failures, "non_quality_cost", body.NonQualityCost, Presence.Optional, 0m, MaxAmount);
        if (body.CostCurrency.Value is { Length: not 3 })
        {
            ContractRules.Add(failures, "cost_currency", "The cost currency field must be 3 characters.");
        }
    }
}
