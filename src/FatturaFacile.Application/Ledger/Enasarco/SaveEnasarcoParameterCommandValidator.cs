// <copyright file="SaveEnasarcoParameterCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Linq.Expressions;
using FatturaFacile.Application.Ledger.TaxSettlements;
using FatturaFacile.Domain.Platform;
using FluentValidation;

namespace FatturaFacile.Application.Ledger.Enasarco;

/// <summary>
/// Validates <see cref="SaveEnasarcoParameterCommand"/> (Laravel "EnasarcoController@saveParameter"): the year, a known agent type,
/// the rate and the share (above 0 and at most 100), the ceiling (above 0), a minimum contribution that is not negative and the
/// source (at most 255 characters).
/// </summary>
public sealed class SaveEnasarcoParameterCommandValidator : AbstractValidator<SaveEnasarcoParameterCommand>
{
    private const int SourceMaxLength = 255;

    /// <summary>
    /// Initializes a new instance of the <see cref="SaveEnasarcoParameterCommandValidator"/> class.
    /// </summary>
    public SaveEnasarcoParameterCommandValidator()
    {
        _ = RuleFor(c => c.Year)
            .NotNull()
            .WithMessage("The year field is required.")
            .OverridePropertyName("year");
        _ = RuleFor(c => c.Year)
            .InclusiveBetween(CalculateTaxSettlementCommandValidator.MinYear, CalculateTaxSettlementCommandValidator.MaxYear)
            .When(c => c.Year is not null)
            .WithMessage($"The year field must be between {CalculateTaxSettlementCommandValidator.MinYear} and {CalculateTaxSettlementCommandValidator.MaxYear}.")
            .OverridePropertyName("year");
        _ = RuleFor(c => c.AgentType)
            .NotNull()
            .WithMessage("The agent type field is required.")
            .OverridePropertyName("agent_type");
        _ = RuleFor(c => c.AgentType)
            .Must(EnasarcoAgentTypes.IsValid)
            .When(c => c.AgentType is not null)
            .WithMessage("The selected agent type is invalid.")
            .OverridePropertyName("agent_type");
        AboveZeroUpToHundred(c => c.RatePercent, "rate_percent", "rate percent");
        AboveZeroUpToHundred(c => c.AgentSharePercent, "agent_share_percent", "agent share percent");
        _ = RuleFor(c => c.AnnualCeiling)
            .NotNull()
            .WithMessage("The annual ceiling field is required.")
            .OverridePropertyName("annual_ceiling");
        _ = RuleFor(c => c.AnnualCeiling)
            .GreaterThan(0m)
            .When(c => c.AnnualCeiling is not null)
            .WithMessage("The annual ceiling field must be greater than 0.")
            .OverridePropertyName("annual_ceiling");
        _ = RuleFor(c => c.MinimumContribution)
            .GreaterThanOrEqualTo(0m)
            .When(c => c.MinimumContribution is not null)
            .WithMessage("The minimum contribution field must be at least 0.")
            .OverridePropertyName("minimum_contribution");
        _ = RuleFor(c => c.Source)
            .NotEmpty()
            .WithMessage("The source field is required.")
            .OverridePropertyName("source");
        _ = RuleFor(c => c.Source)
            .MaximumLength(SourceMaxLength)
            .WithMessage($"The source field must not be greater than {SourceMaxLength} characters.")
            .OverridePropertyName("source");
    }

    private void AboveZeroUpToHundred(Expression<Func<SaveEnasarcoParameterCommand, decimal?>> property, string field, string label)
    {
        var value = property.Compile();
        _ = RuleFor(property)
            .NotNull()
            .WithMessage($"The {label} field is required.")
            .OverridePropertyName(field);
        _ = RuleFor(property)
            .GreaterThan(0m)
            .When(c => value(c) is not null)
            .WithMessage($"The {label} field must be greater than 0.")
            .OverridePropertyName(field);
        _ = RuleFor(property)
            .LessThanOrEqualTo(100m)
            .When(c => value(c) is not null)
            .WithMessage($"The {label} field must not be greater than 100.")
            .OverridePropertyName(field);
    }
}
