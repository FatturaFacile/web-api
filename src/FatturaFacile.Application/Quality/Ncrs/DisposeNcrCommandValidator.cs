// <copyright file="DisposeNcrCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Clm.Common;
using FatturaFacile.Application.RecurringContracts.Common;
using FatturaFacile.Domain.Quality;
using FluentValidation;

namespace FatturaFacile.Application.Quality.Ncrs;

/// <summary>Validates <see cref="DisposeNcrCommand"/>.</summary>
public sealed class DisposeNcrCommandValidator : AbstractValidator<DisposeNcrCommand>
{
    /// <summary>Initializes a new instance of the <see cref="DisposeNcrCommandValidator"/> class.</summary>
    public DisposeNcrCommandValidator()
    {
        this.Check((command, failures) =>
        {
            ContractRules.OneOf(failures, "disposition", command.Disposition, Presence.Required, NcrVocabulary.Dispositions);
            var concession = string.Equals(command.Disposition.Value, NcrVocabulary.UseAsIs, StringComparison.Ordinal);
            ContractRules.Text(failures, "disposition_notes", command.DispositionNotes, concession ? Presence.Required : Presence.Optional, 2000);
            NcrRules.Costs(failures, command);
        });
    }
}
