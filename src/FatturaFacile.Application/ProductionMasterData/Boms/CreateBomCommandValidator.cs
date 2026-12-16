// <copyright file="CreateBomCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Clm.Common;
using FatturaFacile.Application.RecurringContracts.Common;
using FluentValidation;

namespace FatturaFacile.Application.ProductionMasterData.Boms;

/// <summary>Validates a new revision.</summary>
public sealed class CreateBomCommandValidator : AbstractValidator<CreateBomCommand>
{
    /// <summary>Initializes a new instance of the <see cref="CreateBomCommandValidator"/> class.</summary>
    /// <param name="references">The references.</param>
    public CreateBomCommandValidator(BomReferences references)
    {
        this.Check((command, failures) =>
        {
            _ = ContractRules.Filled(failures, "mfg_item_id", command.MfgItemId, Presence.Required);
            ContractRules.Text(failures, "name", command.Name, Presence.Required, 200);
            BomRules.CheckHeader(failures, command);
            if (command.Components.Value is { } lines)
            {
                BomRules.CheckLines(failures, lines, changes: false);
            }
            else
            {
                ContractRules.Add(failures, "components", "The components field is required.");
            }
        });
        this.CheckLookups((command, failures, cancellationToken) => references.CheckAsync(failures, command.MfgItemId.Value, command.Components.Value, cancellationToken));
    }
}
