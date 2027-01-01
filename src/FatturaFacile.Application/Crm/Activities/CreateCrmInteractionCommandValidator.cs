// <copyright file="CreateCrmInteractionCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Crm;
using FluentValidation;

namespace FatturaFacile.Application.Crm.Activities;

/// <summary>Validates <see cref="CreateCrmInteractionCommand"/>.</summary>
public sealed class CreateCrmInteractionCommandValidator : AbstractValidator<CreateCrmInteractionCommand>
{
    private static readonly string?[] Allowed = [CrmActivityTypes.Call, CrmActivityTypes.Email, CrmActivityTypes.Note, CrmActivityTypes.Meeting];

    /// <summary>Initializes a new instance of the <see cref="CreateCrmInteractionCommandValidator"/> class.</summary>
    public CreateCrmInteractionCommandValidator()
    {
        _ = RuleFor(c => c.Type).Must(v => Allowed.Contains(v, StringComparer.Ordinal)).WithMessage("The interaction type is not valid.");
        _ = RuleFor(c => c.Subject).NotEmpty().MaximumLength(200);
        _ = RuleFor(c => c.Outcome).MaximumLength(100);
        _ = RuleFor(c => c.DurationMinutes).GreaterThanOrEqualTo(1).When(c => c.DurationMinutes is not null);
        _ = RuleFor(c => c.Location).MaximumLength(255);
    }
}
