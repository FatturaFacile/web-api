// <copyright file="AddCrmLeadEventCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Domain.Crm;
using FluentValidation;

namespace FatturaFacile.Application.Crm.Leads;

/// <summary>Validates <see cref="AddCrmLeadEventCommand"/>.</summary>
public sealed class AddCrmLeadEventCommandValidator : AbstractValidator<AddCrmLeadEventCommand>
{
    /// <summary>Initializes a new instance of the <see cref="AddCrmLeadEventCommandValidator"/> class.</summary>
    /// <param name="clock">The clock.</param>
    public AddCrmLeadEventCommandValidator(IDateTimeProvider clock)
    {
        ArgumentNullException.ThrowIfNull(clock);
        _ = RuleFor(c => c.Type).NotEmpty().Must(v => v is not null && CrmLeadEventTypes.All.Contains(v, StringComparer.Ordinal)).OverridePropertyName("type");
        _ = RuleFor(c => c.OccurredAt).Must(v => v is null || v <= clock.UtcNow.AddMinutes(5)).OverridePropertyName("occurred_at").WithMessage("The date cannot be in the future.");
        _ = RuleFor(c => c.ExternalId).MaximumLength(191).OverridePropertyName("external_id");
    }
}
