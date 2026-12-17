// <copyright file="VerifyCapaEffectivenessCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Clm.Common;
using FatturaFacile.Application.RecurringContracts.Common;
using FatturaFacile.Domain.Quality;
using FluentValidation;

namespace FatturaFacile.Application.Quality.Capa;

/// <summary>Validates <see cref="VerifyCapaEffectivenessCommand"/>.</summary>
public sealed class VerifyCapaEffectivenessCommandValidator : AbstractValidator<VerifyCapaEffectivenessCommand>
{
    /// <summary>Initializes a new instance of the <see cref="VerifyCapaEffectivenessCommandValidator"/> class.</summary>
    public VerifyCapaEffectivenessCommandValidator()
    {
            this.Check((command, failures) =>
            {
                ContractRules.OneOf(failures, "result", command.Result, Presence.Required, QualityVocabulary.EffectivenessResults);
                ContractRules.Text(failures, "notes", command.Notes, Presence.Optional, 4000);
            });
    }
}
