// <copyright file="SendMessageCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Communication;
using FluentValidation;

namespace FatturaFacile.Application.Communication;

/// <summary>Validates <see cref="SendMessageCommand"/>.</summary>
public sealed class SendMessageCommandValidator : AbstractValidator<SendMessageCommand>
{
    /// <summary>Initializes a new instance of the <see cref="SendMessageCommandValidator"/> class.</summary>
    public SendMessageCommandValidator()
    {
        _ = RuleFor(c => c.Input.Channel).Must(v => CommunicationChannelCodes.All.Contains(v, StringComparer.Ordinal))
            .OverridePropertyName("channel").WithMessage("Unsupported channel.");
        _ = RuleFor(c => c.Input.Recipient).Must((c, v) => CommunicationRules.IsRecipient(c.Input.Channel, v))
            .OverridePropertyName("recipient").WithMessage("The recipient is not valid for this channel.");
        _ = RuleFor(c => c.Input.TemplateCode).Must(CommunicationRules.IsCode).OverridePropertyName("template_code").WithMessage("Unsupported code.");
        _ = RuleFor(c => c.Input.Locale).Must(v => v is null || CommunicationRules.NormalizeLocale(v) is not null)
            .OverridePropertyName("locale").WithMessage("Unsupported language.");
        _ = RuleFor(c => c.Input.Variables).Must(CommunicationRules.AreVariables).OverridePropertyName("variables").WithMessage("Variables are at most 50 short texts or numbers.");
    }
}
