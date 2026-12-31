// <copyright file="ReceiveInboundMessageCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Communication;
using FluentValidation;

namespace FatturaFacile.Application.Communication;

/// <summary>Validates <see cref="ReceiveInboundMessageCommand"/>.</summary>
public sealed class ReceiveInboundMessageCommandValidator : AbstractValidator<ReceiveInboundMessageCommand>
{
    /// <summary>Initializes a new instance of the <see cref="ReceiveInboundMessageCommandValidator"/> class.</summary>
    public ReceiveInboundMessageCommandValidator()
    {
        _ = RuleFor(c => c.Input.Channel).Must(v => CommunicationChannelCodes.All.Contains(v, StringComparer.Ordinal))
            .OverridePropertyName("channel").WithMessage("Unsupported channel.");
        _ = RuleFor(c => c.Input.Address).Must(v => InboundMessageRules.IsText(v, InboundMessageRules.MaxAddressLength))
            .OverridePropertyName("address").WithMessage("The address is required, at most 190 characters.");
        _ = RuleFor(c => c.Input.Name).Must(v => v is null || v.Length <= InboundMessageRules.MaxNameLength)
            .OverridePropertyName("name").WithMessage("The name is at most 160 characters.");
        _ = RuleFor(c => c.Input.Subject).Must(v => v is null || v.Length <= InboundMessageRules.MaxSubjectLength)
            .OverridePropertyName("subject").WithMessage("The subject is at most 255 characters.");
        _ = RuleFor(c => c.Input.Body).Must(v => InboundMessageRules.IsText(v, InboundMessageRules.MaxBodyLength))
            .OverridePropertyName("body").WithMessage("The text is required, at most 20000 characters.");
    }
}
