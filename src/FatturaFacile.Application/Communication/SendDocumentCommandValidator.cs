// <copyright file="SendDocumentCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Communication;
using FluentValidation;

namespace FatturaFacile.Application.Communication;

/// <summary>Validates <see cref="SendDocumentCommand"/>.</summary>
public sealed class SendDocumentCommandValidator : AbstractValidator<SendDocumentCommand>
{
    private const int MaxMessageLength = 1000;

    private static readonly string[] Types = [CommunicationPlaceholders.Invoice, CommunicationPlaceholders.Quote, CommunicationPlaceholders.DeliveryNote];

    /// <summary>Initializes a new instance of the <see cref="SendDocumentCommandValidator"/> class.</summary>
    public SendDocumentCommandValidator()
    {
        _ = RuleFor(c => c.Input.DocumentType)
            .Must(v => Types.Contains(v, StringComparer.Ordinal))
            .OverridePropertyName("document_type").WithMessage("Unsupported document type.");
        _ = RuleFor(c => c.Input.DocumentId).NotNull().OverridePropertyName("document_id").WithMessage("The document is required.");
        _ = RuleFor(c => c.Input.Channel).Must(v => CommunicationChannelCodes.All.Contains(v, StringComparer.Ordinal))
            .OverridePropertyName("channel").WithMessage("Unsupported channel.");
        _ = RuleFor(c => c.Input.Recipient).Must((c, v) => string.IsNullOrEmpty(v) || CommunicationRules.IsRecipient(c.Input.Channel, v))
            .OverridePropertyName("recipient").WithMessage("The recipient is not valid for this channel.");
        _ = RuleFor(c => c.Input.Message).MaximumLength(MaxMessageLength).OverridePropertyName("message").WithMessage("The message is too long.");
        _ = RuleFor(c => c.Input.Locale).Must(v => v is null || CommunicationRules.NormalizeLocale(v) is not null)
            .OverridePropertyName("locale").WithMessage("Unsupported language.");
    }
}
