// <copyright file="CreateQmcNcrCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Clm.Common;
using FatturaFacile.Application.RecurringContracts.Common;
using FatturaFacile.Domain.Quality;
using FluentValidation;

namespace FatturaFacile.Application.QualityMaintenance.Ncrs;

/// <summary>Validates <see cref="CreateQmcNcrCommand"/>.</summary>
public sealed class CreateQmcNcrCommandValidator : AbstractValidator<CreateQmcNcrCommand>
{
    /// <summary>Initializes a new instance of the <see cref="CreateQmcNcrCommandValidator"/> class.</summary>
    /// <param name="rules">The rules.</param>
    public CreateQmcNcrCommandValidator(NcrValidation rules)
    {
        this.Check((command, failures) =>
        {
            NcrValidation.Check(failures, command, creating: true);
            ContractRules.OneOf(failures, "source", command.Source, Presence.Optional, QualityVocabulary.Sources);
        });
        this.CheckLookups((command, failures, cancellationToken) => rules.CheckReferencesAsync(failures, command.OwnerId, command.ProductId, cancellationToken));
    }
}
