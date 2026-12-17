// <copyright file="TransitionNonconformityCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Clm.Common;
using FatturaFacile.Application.RecurringContracts.Common;
using FatturaFacile.Domain.Quality;
using FluentValidation;

namespace FatturaFacile.Application.Quality.Nonconformities;

/// <summary>Validates a workflow move.</summary>
public sealed class TransitionNonconformityCommandValidator : AbstractValidator<TransitionNonconformityCommand>
{
    /// <summary>Initializes a new instance of the <see cref="TransitionNonconformityCommandValidator"/> class.</summary>
    public TransitionNonconformityCommandValidator()
    {
        this.Check((command, failures) =>
        {
            ContractRules.OneOf(failures, "to", command.To, Presence.Required, QualityVocabulary.TransitionTargets);
            ContractRules.Text(failures, "notes", command.Notes, Presence.Optional, 2000);
        });
    }
}
