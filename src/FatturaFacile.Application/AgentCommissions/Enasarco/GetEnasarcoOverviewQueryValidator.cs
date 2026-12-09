// <copyright file="GetEnasarcoOverviewQueryValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.AgentCommissions.Common;
using FluentValidation;

namespace FatturaFacile.Application.AgentCommissions.Enasarco;

/// <summary>
/// Validates <see cref="GetEnasarcoOverviewQuery"/> (the rules of the Laravel "EnasarcoOverviewRequest").
/// </summary>
public sealed class GetEnasarcoOverviewQueryValidator : AbstractValidator<GetEnasarcoOverviewQuery>
{
    /// <summary>
    /// Initializes a new instance of the <see cref="GetEnasarcoOverviewQueryValidator"/> class.
    /// </summary>
    public GetEnasarcoOverviewQueryValidator()
    {
        _ = RuleFor(q => q.Year).Custom((value, context) => YearRules.Check(value, "year", required: false, context));
        _ = RuleFor(q => q.AgentProfileId)
            .Must(value => QueryText.Clean(value) is null || QueryText.Uuid(value) is not null)
            .WithMessage("The agent profile id field must be a valid UUID.")
            .OverridePropertyName("agent_profile_id");
    }
}
