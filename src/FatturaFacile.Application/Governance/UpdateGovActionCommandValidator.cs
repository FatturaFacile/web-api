// <copyright file="UpdateGovActionCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Governance;
using FluentValidation;

namespace FatturaFacile.Application.Governance;

/// <summary>Validates <see cref="UpdateGovActionCommand"/>.</summary>
public sealed class UpdateGovActionCommandValidator : AbstractValidator<UpdateGovActionCommand>
{
    /// <summary>Initializes a new instance of the <see cref="UpdateGovActionCommandValidator"/> class.</summary>
    public UpdateGovActionCommandValidator()
    {
        _ = RuleFor(c => c.Input.Title).NotEmpty().MaximumLength(GovRisk.TitleMaxLength).OverridePropertyName("title").When(c => c.Input.TitleSent);
        _ = RuleFor(c => c.Input.Description).MaximumLength(GovRisk.TextMaxLength).OverridePropertyName("description");
        _ = RuleFor(c => c.Input.OwnerId).NotNull().OverridePropertyName("owner_id").When(c => c.Input.OwnerIdSent);
        _ = RuleFor(c => c.Input.DueDate).NotNull().OverridePropertyName("due_date").When(c => c.Input.DueDateSent);
    }
}
