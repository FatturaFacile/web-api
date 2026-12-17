// <copyright file="VerifyEightDEffectivenessCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Clm.Common;
using FatturaFacile.Application.RecurringContracts.Common;
using FatturaFacile.Domain.Quality;
using FluentValidation;

namespace FatturaFacile.Application.QualityMaintenance.EightD;

/// <summary>Validates <see cref="VerifyEightDEffectivenessCommand"/>.</summary>
public sealed class VerifyEightDEffectivenessCommandValidator : AbstractValidator<VerifyEightDEffectivenessCommand>
{
    /// <summary>Initializes a new instance of the <see cref="VerifyEightDEffectivenessCommandValidator"/> class.</summary>
    public VerifyEightDEffectivenessCommandValidator()
    {
        this.Check((command, failures) =>
        {
            ContractRules.OneOf(failures, "result", command.Result, Presence.Required, QualityVocabulary.EffectivenessResults);
            ContractRules.Text(failures, "notes", command.Notes, Presence.Optional, 5000);
        });
    }
}
