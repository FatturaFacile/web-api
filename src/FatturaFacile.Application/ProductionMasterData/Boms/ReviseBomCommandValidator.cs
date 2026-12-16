// <copyright file="ReviseBomCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Clm.Common;
using FatturaFacile.Application.RecurringContracts.Common;
using FluentValidation;

namespace FatturaFacile.Application.ProductionMasterData.Boms;

/// <summary>Validates a new revision copied from an existing one.</summary>
public sealed class ReviseBomCommandValidator : AbstractValidator<ReviseBomCommand>
{
    /// <summary>Initializes a new instance of the <see cref="ReviseBomCommandValidator"/> class.</summary>
    /// <param name="references">The references.</param>
    public ReviseBomCommandValidator(BomReferences references)
    {
        this.Check((command, failures) =>
        {
            ContractRules.Text(failures, "new_revision", command.NewRevision, Presence.Optional, 20);
            ContractRules.Text(failures, "reason", command.Reason, Presence.Required, 1000);
            if (command.Components.Value is { } lines)
            {
                BomRules.CheckLines(failures, lines, changes: true);
            }
        });
        this.CheckLookups((command, failures, cancellationToken) => references.CheckAsync(failures, itemId: null, command.Components.Value, cancellationToken));
    }
}
