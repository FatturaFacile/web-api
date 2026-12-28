// <copyright file="InboundEmailPayloadValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Communication;
using FluentValidation;

namespace FatturaFacile.Application.Communication;

/// <summary>Validates <see cref="InboundEmailPayload"/>.</summary>
public sealed class InboundEmailPayloadValidator : AbstractValidator<InboundEmailPayload>
{
    /// <summary>Initializes a new instance of the <see cref="InboundEmailPayloadValidator"/> class.</summary>
    public InboundEmailPayloadValidator()
    {
        _ = RuleFor(p => p.From).Must(v => v?.Length <= InboundMessageRules.MaxAddressLength && CommunicationRules.IsRecipient(CommunicationChannelCodes.Email, v))
            .OverridePropertyName("from").WithMessage("Send the e-mail address of the sender.");
        _ = RuleFor(p => p.FromName).Must(v => v is null || v.Length <= InboundMessageRules.MaxNameLength)
            .OverridePropertyName("from_name").WithMessage("The name is at most 160 characters.");
        _ = RuleFor(p => p.Subject).Must(v => v is null || v.Length <= InboundMessageRules.MaxSubjectLength)
            .OverridePropertyName("subject").WithMessage("The subject is at most 255 characters.");
        _ = RuleFor(p => p.Text).Must(v => InboundMessageRules.IsText(v, InboundMessageRules.MaxBodyLength))
            .OverridePropertyName("text").WithMessage("The text is required, at most 20000 characters.");
    }
}
