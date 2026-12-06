// <copyright file="VerifyTwoFactorChallengeCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using FluentValidation;

namespace FatturaFacile.Application.Iam.Challenge;

/// <summary>
/// Validates <see cref="VerifyTwoFactorChallengeCommand"/>.
/// </summary>
public sealed class VerifyTwoFactorChallengeCommandValidator : AbstractValidator<VerifyTwoFactorChallengeCommand>
{
    /// <summary>
    /// Initializes a new instance of the <see cref="VerifyTwoFactorChallengeCommandValidator"/> class.
    /// </summary>
    public VerifyTwoFactorChallengeCommandValidator()
    {
        _ = RuleFor(r => r.ChallengeToken).NotEmpty().Length(64).OverridePropertyName("challenge_token");
        _ = RuleFor(r => r.Code)
            .NotEmpty()
            .When(r => string.IsNullOrWhiteSpace(r.RecoveryCode) && string.IsNullOrWhiteSpace(r.EmailCode) && string.IsNullOrWhiteSpace(r.SmsCode) && string.IsNullOrWhiteSpace(r.PushRequestId))
            .WithMessage("The code field is required when no other answer is present.")
            .OverridePropertyName("code");
        _ = RuleFor(r => r.Code).MaximumLength(16).OverridePropertyName("code");
        _ = RuleFor(r => r.RecoveryCode).MaximumLength(32).OverridePropertyName("recovery_code");
        _ = RuleFor(r => r.EmailCode).MaximumLength(16).OverridePropertyName("email_code");
        _ = RuleFor(r => r.SmsCode).MaximumLength(16).OverridePropertyName("sms_code");
        _ = RuleFor(r => r.PushRequestId)
            .Must(value => Guid.TryParse(value, CultureInfo.InvariantCulture, out _))
            .When(r => !string.IsNullOrEmpty(r.PushRequestId))
            .WithMessage("The push.request id must be a valid UUID.")
            .OverridePropertyName("push.request_id");
        _ = RuleFor(r => r.DeviceName).MaximumLength(120).OverridePropertyName("device_name");
    }
}
