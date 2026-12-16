// <copyright file="UpdateBomCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Clm.Common;
using FatturaFacile.Application.ProductionMasterData.Common;
using FatturaFacile.Application.RecurringContracts.Common;
using FluentValidation;

namespace FatturaFacile.Application.ProductionMasterData.Boms;

/// <summary>Validates the changes of a draft revision.</summary>
public sealed class UpdateBomCommandValidator : AbstractValidator<UpdateBomCommand>
{
    /// <summary>Initializes a new instance of the <see cref="UpdateBomCommandValidator"/> class.</summary>
    /// <param name="references">The references.</param>
    public UpdateBomCommandValidator(BomReferences references)
    {
        this.Check((command, failures) =>
        {
            MasterDataRules.Prohibited(failures, "mfg_item_id", command.MfgItemId.Value is not null);
            MasterDataRules.Prohibited(failures, "bom_number", command.BomNumber.Value is not null);
            MasterDataRules.Prohibited(failures, "revision", command.Revision.Value is not null);
            ContractRules.Text(failures, "name", command.Name, Presence.RequiredWhenSent, 200);
            BomRules.CheckHeader(failures, command);
            if (command.Components.Value is { } lines)
            {
                BomRules.CheckLines(failures, lines, changes: false);
            }
        });
        this.CheckLookups((command, failures, cancellationToken) => references.CheckAsync(failures, itemId: null, command.Components.Value, cancellationToken));
    }
}
