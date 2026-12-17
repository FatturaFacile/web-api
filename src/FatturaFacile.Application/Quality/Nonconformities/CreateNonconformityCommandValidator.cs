// <copyright file="CreateNonconformityCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Clm.Common;
using FatturaFacile.Application.RecurringContracts.Common;
using FatturaFacile.Domain.Quality;
using FluentValidation;

namespace FatturaFacile.Application.Quality.Nonconformities;

/// <summary>Validates a new non-conformity.</summary>
public sealed class CreateNonconformityCommandValidator : AbstractValidator<CreateNonconformityCommand>
{
    /// <summary>Initializes a new instance of the <see cref="CreateNonconformityCommandValidator"/> class.</summary>
    /// <param name="references">The references.</param>
    public CreateNonconformityCommandValidator(NonconformityReferences references)
    {
        this.Check((command, failures) =>
        {
            NonconformityRules.Check(failures, command, creating: true);
            ContractRules.OneOf(failures, "source", command.Source, Presence.Required, QualityVocabulary.Sources);
        });
        this.CheckLookups((command, failures, cancellationToken) => references.CheckAsync(failures, command, cancellationToken));
    }
}
