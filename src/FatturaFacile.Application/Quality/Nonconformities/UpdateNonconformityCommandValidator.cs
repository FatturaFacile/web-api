// <copyright file="UpdateNonconformityCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Clm.Common;
using FatturaFacile.Application.RecurringContracts.Common;
using FluentValidation;

namespace FatturaFacile.Application.Quality.Nonconformities;

/// <summary>Validates a change of a non-conformity.</summary>
public sealed class UpdateNonconformityCommandValidator : AbstractValidator<UpdateNonconformityCommand>
{
    /// <summary>Initializes a new instance of the <see cref="UpdateNonconformityCommandValidator"/> class.</summary>
    /// <param name="references">The references.</param>
    public UpdateNonconformityCommandValidator(NonconformityReferences references)
    {
        this.Check((command, failures) =>
        {
            NonconformityRules.Check(failures, command, creating: false);
            ContractRules.Text(failures, "root_cause", command.RootCause, Presence.Optional, 4000);
        });
        this.CheckLookups((command, failures, cancellationToken) => references.CheckAsync(failures, command, cancellationToken));
    }
}
