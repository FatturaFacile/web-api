// <copyright file="AddAgendaItemCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FluentValidation;

namespace FatturaFacile.Application.Associations.Meetings;

/// <summary>Validates <see cref="AddAgendaItemCommand"/>.</summary>
public sealed class AddAgendaItemCommandValidator : AbstractValidator<AddAgendaItemCommand>
{
    /// <summary>Initializes a new instance of the <see cref="AddAgendaItemCommandValidator"/> class.</summary>
    public AddAgendaItemCommandValidator()
    {
        _ = RuleFor(x => x.Title).NotEmpty().MaximumLength(255).OverridePropertyName("title");
        _ = RuleFor(x => x.Description).MaximumLength(10000).OverridePropertyName("description");
    }
}
