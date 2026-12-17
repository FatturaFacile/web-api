// <copyright file="CreateCapaActionCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Clm.Common;
using FatturaFacile.Application.RecurringContracts.Common;
using FatturaFacile.Domain.Quality;
using FluentValidation;

namespace FatturaFacile.Application.Quality.Capa;

/// <summary>Validates <see cref="CreateCapaActionCommand"/>.</summary>
public sealed class CreateCapaActionCommandValidator : AbstractValidator<CreateCapaActionCommand>
{
    /// <summary>Initializes a new instance of the <see cref="CreateCapaActionCommandValidator"/> class.</summary>
    /// <param name="rules">The shared rules.</param>
    public CreateCapaActionCommandValidator(CapaRules rules)
    {
        this.Check((command, failures) =>
        {
            CapaRules.Check(failures, command, creating: true);
            ContractRules.OneOf(failures, "type", command.Type, Presence.Optional, QualityVocabulary.ActionTypes);
        });
        this.CheckLookups((command, failures, cancellationToken) => rules.CheckReferencesAsync(failures, command, cancellationToken));
    }
}
