// <copyright file="UpdateCrmActivityCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Crm;
using FluentValidation;

namespace FatturaFacile.Application.Crm.Activities;

/// <summary>Validates <see cref="UpdateCrmActivityCommand"/>.</summary>
public sealed class UpdateCrmActivityCommandValidator : AbstractValidator<UpdateCrmActivityCommand>
{
    private static readonly string[] Allowed = [CrmActivityStatuses.Pending, CrmActivityStatuses.InProgress, CrmActivityStatuses.Cancelled];

    /// <summary>Initializes a new instance of the <see cref="UpdateCrmActivityCommandValidator"/> class.</summary>
    public UpdateCrmActivityCommandValidator()
    {
        _ = RuleFor(c => c.Subject.Value).NotEmpty().MaximumLength(200).OverridePropertyName("subject").When(c => c.Subject.HasValue);
        _ = RuleFor(c => c.Priority.Value).Must(v => v is null || CrmActivityPriorities.All.Contains(v, StringComparer.Ordinal)).OverridePropertyName("priority").WithMessage("The priority is not valid.");
        _ = RuleFor(c => c.Status.Value).Must(v => v is null || Allowed.Contains(v, StringComparer.Ordinal)).OverridePropertyName("status").WithMessage("The status is not valid.");
        _ = RuleFor(c => c.DurationMinutes.Value).GreaterThanOrEqualTo(1).OverridePropertyName("duration_minutes").When(c => c.DurationMinutes.Value is not null);
        _ = RuleFor(c => c.Location.Value).MaximumLength(255).OverridePropertyName("location");
    }
}
