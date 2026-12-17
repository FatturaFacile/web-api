// <copyright file="VerifyQualityEightDCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Clm.Common;
using FatturaFacile.Application.RecurringContracts.Common;
using FluentValidation;

namespace FatturaFacile.Application.Quality.EightD;

/// <summary>Validates <see cref="VerifyQualityEightDCommand"/>.</summary>
public sealed class VerifyQualityEightDCommandValidator : AbstractValidator<VerifyQualityEightDCommand>
{
    /// <summary>Initializes a new instance of the <see cref="VerifyQualityEightDCommandValidator"/> class.</summary>
    public VerifyQualityEightDCommandValidator()
    {
        this.Check((command, failures) =>
        {
            ContractRules.OneOf(failures, "outcome", command.Outcome, Presence.Required, QualityEightDVocabulary.Outcomes);
            ContractRules.Text(failures, "notes", command.Notes, Presence.Optional, 4000);
        });
    }
}
