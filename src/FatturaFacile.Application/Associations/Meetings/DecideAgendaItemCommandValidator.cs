// <copyright file="DecideAgendaItemCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FluentValidation;

namespace FatturaFacile.Application.Associations.Meetings;

/// <summary>Validates <see cref="DecideAgendaItemCommand"/>.</summary>
public sealed class DecideAgendaItemCommandValidator : AbstractValidator<DecideAgendaItemCommand>
{
    /// <summary>Initializes a new instance of the <see cref="DecideAgendaItemCommandValidator"/> class.</summary>
    public DecideAgendaItemCommandValidator()
    {
        _ = RuleFor(x => x.Approved).NotNull().OverridePropertyName("approved");
        _ = RuleFor(x => x.Notes).MaximumLength(2000).OverridePropertyName("notes");
    }
}
