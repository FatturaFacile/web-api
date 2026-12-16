// <copyright file="DebtLegalErrors.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Exceptions;

namespace FatturaFacile.Application.DebtCollection.Common;

/// <summary>The errors of the legal side of the dunning module: the enforcement dossiers, the messa in mora, the exclusions and the payment plans.</summary>
public static class DebtLegalErrors
{
    /// <summary>The dossier does not exist.</summary>
    /// <returns>The error.</returns>
    public static EntityNotFoundException DossierNotFound() => new("debt_collection_dossier_not_found", "The dossier was not found.", parameters: null);

    /// <summary>The exclusion does not exist.</summary>
    /// <returns>The error.</returns>
    public static EntityNotFoundException ExclusionNotFound() => new("debt_collection_exclusion_not_found", "The exclusion was not found.", parameters: null);

    /// <summary>The payment plan does not exist.</summary>
    /// <returns>The error.</returns>
    public static EntityNotFoundException PlanNotFound() => new("debt_collection_plan_not_found", "The payment plan was not found.", parameters: null);

    /// <summary>The Betreibung applies to Swiss debtors only.</summary>
    /// <returns>The error.</returns>
    public static BusinessRuleViolationException NotSwissDebtor() =>
        new("debt_collection_not_swiss_debtor", "The Betreibung applies to debtors in Switzerland.");

    /// <summary>The messa in mora applies to Italian debtors only.</summary>
    /// <returns>The error.</returns>
    public static BusinessRuleViolationException NotItalianDebtor() =>
        new("debt_collection_not_italian_debtor", "The messa in mora applies to Italian debtors.");

    /// <summary>The selected items are not overdue open items of the customer.</summary>
    /// <returns>The error.</returns>
    public static BusinessRuleViolationException ItemNotOverdue() =>
        new("debt_collection_item_not_overdue", "Select overdue open items of the customer.");

    /// <summary>The selected items are in more than one currency.</summary>
    /// <returns>The error.</returns>
    public static BusinessRuleViolationException MixedCurrency() =>
        new("debt_collection_mixed_currency", "The items must share one currency.");

    /// <summary>The exclusion was lifted already.</summary>
    /// <returns>The error.</returns>
    public static BusinessRuleViolationException ExclusionAlreadyReleased() =>
        new("debt_collection_exclusion_already_released", "The exclusion was already released.");

    /// <summary>The installments do not add up to the total of the plan.</summary>
    /// <returns>The error.</returns>
    public static FieldRuleViolationException PlanInvalidSchedule() =>
        new("debt_collection_plan_invalid_schedule", "installments", "The installments must add up to the total of the plan.");

    /// <summary>Only an active plan can be closed.</summary>
    /// <returns>The error.</returns>
    public static BusinessRuleViolationException PlanNotActive() =>
        new("debt_collection_plan_not_active", "Only an active plan can be closed.");

    /// <summary>The dossier was submitted already.</summary>
    /// <returns>The error.</returns>
    public static BusinessRuleViolationException DossierNotSubmittable() =>
        new("debt_collection_dossier_not_submittable", "The dossier was already submitted.");

    /// <summary>The enforcement office did not accept the request.</summary>
    /// <param name="reason">Why the channel refused it.</param>
    /// <returns>The error.</returns>
    public static BusinessRuleViolationException SubmissionFailed(string reason) =>
        new(
            "debt_collection_dossier_submission_failed",
            "The enforcement office did not accept the request: " + reason,
            new Dictionary<string, object?>(StringComparer.Ordinal) { ["reason"] = reason });
}
