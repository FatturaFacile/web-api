// <copyright file="MergeCrmContactsCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FluentValidation;

namespace FatturaFacile.Application.Crm.Merges;

/// <summary>Validates <see cref="MergeCrmContactsCommand"/>.</summary>
public sealed class MergeCrmContactsCommandValidator : AbstractValidator<MergeCrmContactsCommand>
{
    /// <summary>Initializes a new instance of the <see cref="MergeCrmContactsCommandValidator"/> class.</summary>
    public MergeCrmContactsCommandValidator()
    {
        _ = RuleFor(c => c.SurvivorId).NotEmpty().OverridePropertyName("survivor_id");
        _ = RuleFor(c => c.MergedId).NotEmpty().OverridePropertyName("merged_id");
        _ = RuleFor(c => c.MergedId)
            .Must((command, merged) => merged is null || merged != command.SurvivorId)
            .OverridePropertyName("merged_id")
            .WithMessage("A contact cannot be merged into itself.");
    }
}
