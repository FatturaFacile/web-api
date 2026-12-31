// <copyright file="DispatchOmniMessageCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.OmnichannelMessaging;
using FluentValidation;

namespace FatturaFacile.Application.OmnichannelMessaging;

/// <summary>Validates <see cref="DispatchOmniMessageCommand"/>.</summary>
public sealed class DispatchOmniMessageCommandValidator : AbstractValidator<DispatchOmniMessageCommand>
{
    private const int PhoneLength = 30;
    private const int VariableLength = 300;

    /// <summary>Initializes a new instance of the <see cref="DispatchOmniMessageCommandValidator"/> class.</summary>
    public DispatchOmniMessageCommandValidator()
    {
        _ = RuleFor(c => c.Input).NotNull().OverridePropertyName("template_id");
        _ = When(c => c.Input is not null, () =>
        {
            _ = RuleFor(c => c.Input!.TemplateId).NotEmpty().OverridePropertyName("template_id");
            _ = RuleFor(c => c.Input!.EntityType)
                .NotEmpty()
                .Must(t => t is null || OmniLinkedEntityTypes.All.Contains(t, StringComparer.Ordinal))
                .OverridePropertyName("entity_type");
            _ = RuleFor(c => c.Input!.EntityId).NotEmpty().OverridePropertyName("entity_id");
            _ = RuleFor(c => c.Input!.RecipientPhone).MaximumLength(PhoneLength).OverridePropertyName("recipient_phone");
            _ = RuleFor(c => c.Input!.Variables)
                .Must(v => v?.Values.All(x => x is null || x.Length <= VariableLength) != false)
                .OverridePropertyName("variables");
        });
    }
}
