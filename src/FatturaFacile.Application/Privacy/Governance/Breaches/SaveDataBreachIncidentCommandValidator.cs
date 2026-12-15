// <copyright file="SaveDataBreachIncidentCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using FatturaFacile.Application.Messaging;
using FatturaFacile.Domain.Privacy;
using FluentValidation;

namespace FatturaFacile.Application.Privacy.Governance.Breaches;

/// <summary>
/// Validates <see cref="SaveDataBreachIncidentCommand"/> with the rules of Laravel "BreachIncidentRequest".
/// </summary>
public sealed class SaveDataBreachIncidentCommandValidator : AbstractValidator<SaveDataBreachIncidentCommand>
{
    /// <summary>
    /// Initializes a new instance of the <see cref="SaveDataBreachIncidentCommandValidator"/> class.
    /// </summary>
    public SaveDataBreachIncidentCommandValidator()
    {
        _ = RuleFor(c => c.Title.Value)
            .Cascade(CascadeMode.Stop)
            .NotEmpty()
            .WithMessage("The title field is required.")
            .MaximumLength(DataBreachIncident.TitleMaxLength)
            .WithMessage("The title field must not be greater than 255 characters.")
            .OverridePropertyName("title")
            .When(c => c.Id is null || c.Title.HasValue);
        RuleChoice(c => c.Jurisdiction, "jurisdiction", BreachJurisdictions.IsValid);
        RuleChoice(c => c.Severity, "severity", BreachSeverities.IsValid);
        RuleChoice(c => c.RiskToRightsAndFreedoms, "risk_to_rights_and_freedoms", BreachRisks.IsValid);
        _ = RuleFor(c => c.Status.Value)
            .Must(BreachStatuses.IsValid)
            .WithMessage("The selected status is invalid.")
            .OverridePropertyName("status")
            .When(c => c.Status.Value is not null);
        RuleText(c => c.Description, "description", DataBreachIncident.TextMaxLength);
        RuleText(c => c.ContainmentMeasures, "containment measures", DataBreachIncident.TextMaxLength, "containment_measures");
        RuleText(c => c.RemediationPlan, "remediation plan", DataBreachIncident.TextMaxLength, "remediation_plan");
        RuleText(c => c.AuthorityReferenceNumber, "authority reference number", DataBreachIncident.ReferenceMaxLength, "authority_reference_number");
        _ = RuleFor(c => c.AffectedSubjectsCount.Value)
            .GreaterThanOrEqualTo(0)
            .WithMessage("The affected subjects count field must be at least 0.")
            .OverridePropertyName("affected_subjects_count")
            .When(c => c.AffectedSubjectsCount.Value is not null);
        _ = RuleFor(c => c.AffectedDataCategories.Value)
            .Must(categories => categories!.All(category => category.Length <= DataBreachIncident.CategoryMaxLength))
            .WithMessage("The affected data categories field must not be greater than 120 characters.")
            .OverridePropertyName("affected_data_categories")
            .When(c => c.AffectedDataCategories.Value is not null);
    }

    private void RuleChoice(Func<SaveDataBreachIncidentCommand, Optional<string?>> compiled, string key, Func<string?, bool> isValid)
    {
        var label = key.Replace('_', ' ');
        _ = RuleFor(c => compiled(c).Value)
            .Cascade(CascadeMode.Stop)
            .NotEmpty()
            .WithMessage($"The {label} field is required.")
            .Must(value => isValid(value))
            .WithMessage($"The selected {label} is invalid.")
            .OverridePropertyName(key)
            .When(c => c.Id is null || compiled(c).HasValue);
    }

    private void RuleText(Func<SaveDataBreachIncidentCommand, Optional<string?>> compiled, string label, int max, string? key = null)
    {
        _ = RuleFor(c => compiled(c).Value)
            .MaximumLength(max)
            .WithMessage($"The {label} field must not be greater than {max.ToString(CultureInfo.InvariantCulture)} characters.")
            .OverridePropertyName(key ?? label)
            .When(c => compiled(c).Value is not null);
    }
}
