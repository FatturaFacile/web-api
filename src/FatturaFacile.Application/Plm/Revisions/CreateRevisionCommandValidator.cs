// <copyright file="CreateRevisionCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Clm.Common;
using FatturaFacile.Application.RecurringContracts.Common;
using FluentValidation;

namespace FatturaFacile.Application.Plm.Revisions;

/// <summary>Validates a new revision.</summary>
public sealed class CreateRevisionCommandValidator : AbstractValidator<CreateRevisionCommand>
{
    /// <summary>Initializes a new instance of the <see cref="CreateRevisionCommandValidator"/> class.</summary>
    /// <param name="references">The references.</param>
    public CreateRevisionCommandValidator(RevisionReferences references)
    {
        this.Check((command, failures) =>
        {
            _ = ContractRules.Filled(failures, "mfg_item_id", command.MfgItemId, Presence.Required);
            RevisionRules.Check(failures, command, Presence.Required);
        });
        this.CheckLookups((command, failures, cancellationToken) => references.CheckAsync(failures, command.MfgItemId.Value, command, cancellationToken));
    }
}
