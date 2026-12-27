// <copyright file="RecordOmniConsentCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FluentValidation;

namespace FatturaFacile.Application.OmnichannelMessaging;

/// <summary>Validates <see cref="RecordOmniConsentCommand"/>.</summary>
public sealed class RecordOmniConsentCommandValidator : AbstractValidator<RecordOmniConsentCommand>
{
    private static readonly string[] Families = ["whatsapp", "telegram", "sms"];

    /// <summary>Initializes a new instance of the <see cref="RecordOmniConsentCommandValidator"/> class.</summary>
    public RecordOmniConsentCommandValidator()
    {
        _ = RuleFor(c => c.Input.PhoneE164).NotEmpty().MaximumLength(30).OverridePropertyName("phone_e164");
        _ = RuleFor(c => c.Input.ChannelType).NotEmpty().Must(t => Families.Contains(t, StringComparer.Ordinal)).OverridePropertyName("channel_type");
        _ = RuleFor(c => c.Input.UtilityOptIn).NotNull().OverridePropertyName("utility_opt_in");
        _ = RuleFor(c => c.Input.MarketingOptIn).NotNull().OverridePropertyName("marketing_opt_in");
        _ = RuleFor(c => c.Input.ConsentSource).NotEmpty().MaximumLength(60).OverridePropertyName("consent_source");
    }
}
