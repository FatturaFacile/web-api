// <copyright file="RecordChecklistResultCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Clm.Common;
using FatturaFacile.Application.RecurringContracts.Common;
using FatturaFacile.Domain.Quality;
using FluentValidation;

namespace FatturaFacile.Application.Quality.Audits;

/// <summary>Validates <see cref="RecordChecklistResultCommand"/>.</summary>
public sealed class RecordChecklistResultCommandValidator : AbstractValidator<RecordChecklistResultCommand>
{
    /// <summary>Initializes a new instance of the <see cref="RecordChecklistResultCommandValidator"/> class.</summary>
    public RecordChecklistResultCommandValidator()
    {
        this.Check((command, failures) =>
        {
            ContractRules.OneOf(failures, "result", command.Result, Presence.Required, QualityVocabulary.ChecklistResults);
            ContractRules.Text(failures, "notes", command.Notes, Presence.Optional, 4000);
        });
    }
}
