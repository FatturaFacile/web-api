// <copyright file="CreateGovActionCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Governance;
using FluentValidation;

namespace FatturaFacile.Application.Governance;

/// <summary>Validates <see cref="CreateGovActionCommand"/>.</summary>
public sealed class CreateGovActionCommandValidator : AbstractValidator<CreateGovActionCommand>
{
    /// <summary>Initializes a new instance of the <see cref="CreateGovActionCommandValidator"/> class.</summary>
    public CreateGovActionCommandValidator()
    {
        _ = RuleFor(c => c.Input.Title).NotEmpty().MaximumLength(GovRisk.TitleMaxLength).OverridePropertyName("title");
        _ = RuleFor(c => c.Input.Description).MaximumLength(GovRisk.TextMaxLength).OverridePropertyName("description");
        _ = RuleFor(c => c.Input.OwnerId).NotNull().OverridePropertyName("owner_id");
        _ = RuleFor(c => c.Input.DueDate).NotNull().OverridePropertyName("due_date");
    }
}
