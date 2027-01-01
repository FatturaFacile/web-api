// <copyright file="CreateCrmActivityCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Crm;
using FluentValidation;

namespace FatturaFacile.Application.Crm.Activities;

/// <summary>Validates <see cref="CreateCrmActivityCommand"/>.</summary>
public sealed class CreateCrmActivityCommandValidator : AbstractValidator<CreateCrmActivityCommand>
{
    /// <summary>Initializes a new instance of the <see cref="CreateCrmActivityCommandValidator"/> class.</summary>
    public CreateCrmActivityCommandValidator()
    {
        _ = RuleFor(c => c.Subject).NotEmpty().MaximumLength(200);
        _ = RuleFor(c => c.Type).Must(v => v is not null && CrmActivityTypes.All.Contains(v, StringComparer.Ordinal)).WithMessage("The activity type is not valid.");
        _ = RuleFor(c => c.Priority).Must(v => v is null || CrmActivityPriorities.All.Contains(v, StringComparer.Ordinal)).WithMessage("The priority is not valid.");
        _ = RuleFor(c => c.RelatedType).NotEmpty().When(c => c.RelatedId is not null);
        _ = RuleFor(c => c.RelatedType).Must(v => v is null || CrmRelatedTypes.All.Contains(v, StringComparer.Ordinal)).WithMessage("The related type is not valid.");
        _ = RuleFor(c => c.RelatedId).NotNull().When(c => c.RelatedType is not null);
        _ = RuleFor(c => c.DurationMinutes).GreaterThanOrEqualTo(1).When(c => c.DurationMinutes is not null);
        _ = RuleFor(c => c.Location).MaximumLength(255);
    }
}
