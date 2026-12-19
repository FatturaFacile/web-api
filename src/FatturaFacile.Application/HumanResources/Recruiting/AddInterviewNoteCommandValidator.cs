// <copyright file="AddInterviewNoteCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Clm.Common;
using FatturaFacile.Application.HumanResources.TimeRules;
using FatturaFacile.Application.RecurringContracts.Common;
using FluentValidation;

namespace FatturaFacile.Application.HumanResources.Recruiting;

/// <summary>Validates <see cref="AddInterviewNoteCommand"/>.</summary>
public sealed class AddInterviewNoteCommandValidator : AbstractValidator<AddInterviewNoteCommand>
{
    /// <summary>The longest note.</summary>
    public const int MaximumNote = 20_000;

    /// <summary>Initializes a new instance of the <see cref="AddInterviewNoteCommandValidator"/> class.</summary>
    public AddInterviewNoteCommandValidator()
    {
        this.Check<AddInterviewNoteCommand>((command, failures) =>
        {
            TimeRulesValidation.Whole(failures, "rating", command.Rating, Presence.Optional, 1, 5);
            ContractRules.Text(failures, "note", command.Note, Presence.Required, MaximumNote);
        });
    }
}
