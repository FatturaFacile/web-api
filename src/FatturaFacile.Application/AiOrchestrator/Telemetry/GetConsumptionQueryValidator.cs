// <copyright file="GetConsumptionQueryValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Crm;
using FluentValidation;

namespace FatturaFacile.Application.AiOrchestrator.Telemetry;

/// <summary>
/// Validates <see cref="GetConsumptionQuery"/> (the rules of the Laravel "ConsumptionRequest"): the last day may not precede the first.
/// </summary>
public sealed class GetConsumptionQueryValidator : OptionalFieldValidator<GetConsumptionQuery>
{
    /// <summary>
    /// Initializes a new instance of the <see cref="GetConsumptionQueryValidator"/> class.
    /// </summary>
    public GetConsumptionQueryValidator()
    {
        _ = RuleFor(q => q.To.Value)
            .Must((query, to) => to is null || query.From.Value is null || to.Value >= query.From.Value.Value)
            .WithMessage("The to field must be a date after or equal to from.")
            .When(q => q.To.HasValue)
            .OverridePropertyName("to");
    }
}
