// <copyright file="GenerateEnasarcoPrincipalStatementsCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Ledger.TaxSettlements;
using FatturaFacile.Domain.Platform;
using FluentValidation;

namespace FatturaFacile.Application.Ledger.Enasarco;

/// <summary>
/// Validates <see cref="GenerateEnasarcoPrincipalStatementsCommand"/>: the year (2000 to 2100), the quarter (1 to 4) and a known
/// agent type are required; every entry of the optional list of agent types must be a known agent type.
/// </summary>
public sealed class GenerateEnasarcoPrincipalStatementsCommandValidator : AbstractValidator<GenerateEnasarcoPrincipalStatementsCommand>
{
    /// <summary>
    /// Initializes a new instance of the <see cref="GenerateEnasarcoPrincipalStatementsCommandValidator"/> class.
    /// </summary>
    public GenerateEnasarcoPrincipalStatementsCommandValidator()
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
        _ = RuleFor(c => c.Quarter)
            .NotNull()
            .WithMessage("The quarter field is required.")
            .OverridePropertyName("quarter");
        _ = RuleFor(c => c.Quarter)
            .InclusiveBetween(1, 4)
            .When(c => c.Quarter is not null)
            .WithMessage("The quarter field must be between 1 and 4.")
            .OverridePropertyName("quarter");
        _ = RuleFor(c => c.AgentType)
            .NotNull()
            .WithMessage("The agent type field is required.")
            .OverridePropertyName("agent_type");
        _ = RuleFor(c => c.AgentType)
            .Must(EnasarcoAgentTypes.IsValid)
            .When(c => c.AgentType is not null)
            .WithMessage("The selected agent type is invalid.")
            .OverridePropertyName("agent_type");
        _ = RuleForEach(c => c.AgentTypes)
            .Must(EnasarcoAgentTypes.IsValid)
            .WithMessage("The selected agent types is invalid.")
            .OverridePropertyName("agent_types");
    }
}
