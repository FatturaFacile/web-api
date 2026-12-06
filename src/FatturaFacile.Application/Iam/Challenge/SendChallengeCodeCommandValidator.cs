// <copyright file="SendChallengeCodeCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Iam.Factors;
using FluentValidation;

namespace FatturaFacile.Application.Iam.Challenge;

/// <summary>
/// Validates <see cref="SendChallengeCodeCommand"/>.
/// </summary>
public sealed class SendChallengeCodeCommandValidator : AbstractValidator<SendChallengeCodeCommand>
{
    /// <summary>
    /// Initializes a new instance of the <see cref="SendChallengeCodeCommandValidator"/> class.
    /// </summary>
    public SendChallengeCodeCommandValidator()
    {
        _ = RuleFor(r => r.ChallengeToken).NotEmpty().Length(64).OverridePropertyName("challenge_token");
        _ = RuleFor(r => r.Method)
            .Must(FactorMethods.IsCodeChannel)
            .WithMessage("The method must be email or sms.")
            .OverridePropertyName("method");
    }
}
