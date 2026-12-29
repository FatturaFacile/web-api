// <copyright file="RecordConsentCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Associations;
using FluentValidation;

namespace FatturaFacile.Application.Associations.Privacy;

/// <summary>Validates <see cref="RecordConsentCommand"/>.</summary>
public sealed class RecordConsentCommandValidator : AbstractValidator<RecordConsentCommand>
{
    /// <summary>Initializes a new instance of the <see cref="RecordConsentCommandValidator"/> class.</summary>
    /// <param name="timeProvider">The clock.</param>
    public RecordConsentCommandValidator(TimeProvider timeProvider)
    {
        _ = RuleFor(x => x.MemberId)
            .Must((command, member) => member is not null || command.ContactId is not null)
            .WithMessage("A person or a contact is required.")
            .OverridePropertyName("member_id");
        _ = RuleFor(x => x.ActivityId).NotNull().OverridePropertyName("activity_id");
        _ = RuleFor(x => x.Purpose).NotEmpty().MaximumLength(500).OverridePropertyName("purpose");
        _ = RuleFor(x => x.Method)
            .Must(v => v is not null && AssociationConsent.Methods.Contains(v, StringComparer.Ordinal))
            .WithMessage("The selected method is not valid.")
            .OverridePropertyName("method");
        _ = RuleFor(x => x.TextVersion).NotEmpty().MaximumLength(100).OverridePropertyName("text_version");
        _ = RuleFor(x => x.Proof).NotEmpty().MaximumLength(10000).OverridePropertyName("proof");
        _ = RuleFor(x => x.GivenAt)
            .Must(v => v is null || v <= timeProvider.GetUtcNow())
            .WithMessage("The date must not be in the future.")
            .OverridePropertyName("given_at");
    }
}
