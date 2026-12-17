// <copyright file="UpdateRevisionCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Clm.Common;
using FatturaFacile.Application.RecurringContracts.Common;
using FluentValidation;

namespace FatturaFacile.Application.Plm.Revisions;

/// <summary>Validates the changes of a revision.</summary>
public sealed class UpdateRevisionCommandValidator : AbstractValidator<UpdateRevisionCommand>
{
    /// <summary>Initializes a new instance of the <see cref="UpdateRevisionCommandValidator"/> class.</summary>
    /// <param name="references">The references.</param>
    public UpdateRevisionCommandValidator(RevisionReferences references)
    {
        this.Check((command, failures) => RevisionRules.Check(failures, command, Presence.RequiredWhenSent));
        this.CheckLookups((command, failures, cancellationToken) => references.CheckAsync(failures, itemId: null, command, cancellationToken));
    }
}
