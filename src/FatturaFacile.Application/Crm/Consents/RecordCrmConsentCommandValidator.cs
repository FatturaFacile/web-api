// <copyright file="RecordCrmConsentCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Crm.Common;
using FluentValidation;

namespace FatturaFacile.Application.Crm.Consents;

/// <summary>Validates <see cref="RecordCrmConsentCommand"/>.</summary>
public sealed class RecordCrmConsentCommandValidator : AbstractValidator<RecordCrmConsentCommand>
{
    /// <summary>Initializes a new instance of the <see cref="RecordCrmConsentCommandValidator"/> class.</summary>
    public RecordCrmConsentCommandValidator()
    {
        _ = RuleFor(c => c.ContactId)
            .Must((command, _) => (command.ContactId is null) != (command.LeadId is null))
            .OverridePropertyName("contact_id")
            .WithMessage("Give exactly one contact or lead.");
        _ = RuleFor(c => c.Channel).NotEmpty().Must(v => CrmChoices.Allows(v, [.. CrmConsentValues.Channels])).OverridePropertyName("channel").WithMessage("The selected channel is invalid.");
        _ = RuleFor(c => c.Purpose).NotEmpty().Must(v => CrmChoices.Allows(v, [.. CrmConsentValues.Purposes])).OverridePropertyName("purpose").WithMessage("The selected purpose is invalid.");
        _ = RuleFor(c => c.Status).NotEmpty().Must(v => CrmChoices.Allows(v, CrmConsentValues.Granted, CrmConsentValues.Withdrawn)).OverridePropertyName("status").WithMessage("The selected status is invalid.");
        _ = RuleFor(c => c.Source).NotEmpty().Must(v => CrmChoices.Allows(v, [.. CrmConsentValues.Sources])).OverridePropertyName("source").WithMessage("The selected source is invalid.");
        _ = RuleFor(c => c.Evidence).MaximumLength(2000).OverridePropertyName("evidence");
    }
}
