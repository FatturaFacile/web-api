// <copyright file="PostFxRevaluationCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Treasury;
using FluentValidation;

namespace FatturaFacile.Application.Currencies.Revaluations;

/// <summary>Validates the key of a posting.</summary>
public sealed class PostFxRevaluationCommandValidator : AbstractValidator<PostFxRevaluationCommand>
{
    /// <summary>Initializes a new instance of the <see cref="PostFxRevaluationCommandValidator"/> class.</summary>
    public PostFxRevaluationCommandValidator()
    {
        _ = RuleFor(c => c.RequestKey)
            .NotEmpty().WithMessage("The Idempotency-Key header is required to post a revaluation.")
            .Must(k => k is null || (k.Trim().Length >= CurrencyFxRevaluation.KeyMinLength && k.Trim().Length <= CurrencyFxRevaluation.KeyMaxLength))
            .WithMessage("The Idempotency-Key header must have 8 to 100 characters.")
            .OverridePropertyName("idempotency_key");
    }
}
