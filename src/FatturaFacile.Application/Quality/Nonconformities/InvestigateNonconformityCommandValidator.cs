// <copyright file="InvestigateNonconformityCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Clm.Common;
using FluentValidation;

namespace FatturaFacile.Application.Quality.Nonconformities;

/// <summary>Validates the start of an investigation.</summary>
public sealed class InvestigateNonconformityCommandValidator : AbstractValidator<InvestigateNonconformityCommand>
{
    /// <summary>Initializes a new instance of the <see cref="InvestigateNonconformityCommandValidator"/> class.</summary>
    /// <param name="references">The references.</param>
    public InvestigateNonconformityCommandValidator(NonconformityReferences references)
    {
        this.CheckLookups((command, failures, cancellationToken) => references.CheckOwnerAsync(failures, command.OwnerId.Value, cancellationToken));
    }
}
