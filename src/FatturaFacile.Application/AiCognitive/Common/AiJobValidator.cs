// <copyright file="AiJobValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;
using FluentValidation;

namespace FatturaFacile.Application.AiCognitive.Common;

/// <summary>
/// The rules the Laravel "RunAiJobRequest" shares between the endpoints that run an AI job: the optional "limit" is an integer from 1
/// to 500 (the type of "with_anomaly_scan" is checked when the body is read).
/// </summary>
/// <typeparam name="T">The command type.</typeparam>
public abstract class AiJobValidator<T> : AbstractValidator<T>
{
    /// <summary>
    /// Initializes a new instance of the <see cref="AiJobValidator{T}"/> class.
    /// </summary>
    /// <param name="limit">The accessor of the limit of the command.</param>
    protected AiJobValidator(Func<T, Optional<int?>> limit)
    {
        ArgumentNullException.ThrowIfNull(limit);
        _ = RuleFor(c => limit(c).Value)
            .Must(value => value is null or >= AiJobLimits.Min)
            .WithMessage($"The limit field must be at least {AiJobLimits.Min}.")
            .When(c => limit(c).HasValue)
            .OverridePropertyName("limit");
        _ = RuleFor(c => limit(c).Value)
            .Must(value => value is null or <= AiJobLimits.Max)
            .WithMessage($"The limit field must not be greater than {AiJobLimits.Max}.")
            .When(c => limit(c).HasValue)
            .OverridePropertyName("limit");
    }
}
