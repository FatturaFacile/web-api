// <copyright file="ChainPlanInputs.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.DownPayments.Common;

/// <summary>
/// Turns the plan a client sent into the installments the planner computes: the installments of the request, else the preset template.
/// </summary>
public static class ChainPlanInputs
{
    /// <summary>Reads the installments of a plan.</summary>
    /// <param name="plan">The plan as sent.</param>
    /// <returns>The installments, empty when the plan states neither installments nor a template.</returns>
    /// <exception cref="Domain.Exceptions.FieldRuleViolationException">The template does not exist.</exception>
    public static IReadOnlyList<InstallmentInput> Read(ChainPlanSpec plan)
    {
        ArgumentNullException.ThrowIfNull(plan);
        return plan.Installments.Value is { Count: > 0 } rows
            ? [.. rows.Select(ToInput)]
            : FromTemplate(plan.Template.Value);
    }

    private static InstallmentInput ToInput(InstallmentSpec row) =>
        new(row.TriggerType.Value, row.CalculationMode.Value, row.Percentage.Value, row.Amount.Value, row.InstrumentType.Value, row.MilestoneLabel.Value, row.DueDate.Value);

    private static IReadOnlyList<InstallmentInput> FromTemplate(string? template) =>
        string.IsNullOrEmpty(template)
            ? []
            : InstallmentPlanner.Presets().GetValueOrDefault(template) ?? throw DownPaymentErrors.PlanTemplateUnknown();
}
