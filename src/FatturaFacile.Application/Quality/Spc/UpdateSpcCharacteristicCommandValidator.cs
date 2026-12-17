// <copyright file="UpdateSpcCharacteristicCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Clm.Common;
using FatturaFacile.Application.RecurringContracts.Common;
using FatturaFacile.Domain.Quality;
using FluentValidation;

namespace FatturaFacile.Application.Quality.Spc;

/// <summary>Validates <see cref="UpdateSpcCharacteristicCommand"/>.</summary>
public sealed class UpdateSpcCharacteristicCommandValidator : AbstractValidator<UpdateSpcCharacteristicCommand>
{
    /// <summary>Initializes a new instance of the <see cref="UpdateSpcCharacteristicCommandValidator"/> class.</summary>
    /// <param name="rules">The characteristic rules.</param>
    public UpdateSpcCharacteristicCommandValidator(SpcCharacteristicRules rules)
    {
        this.Check((command, failures) =>
        {
            SpcCharacteristicRules.Check(failures, command, creating: false);
            ContractRules.OneOf(failures, "status", command.Status, Presence.RequiredWhenSent, QualityVocabulary.CharacteristicStatuses);
        });
        this.CheckLookups((command, failures, cancellationToken) => rules.CheckReferencesAsync(failures, command, cancellationToken));
    }
}
