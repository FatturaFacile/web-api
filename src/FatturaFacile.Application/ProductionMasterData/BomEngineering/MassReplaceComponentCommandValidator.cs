// <copyright file="MassReplaceComponentCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Clm.Common;
using FatturaFacile.Application.ProductionMasterData.Common;
using FatturaFacile.Application.RecurringContracts.Common;
using FatturaFacile.Domain.Manufacturing;
using FatturaFacile.Domain.Repositories;
using FluentValidation;

namespace FatturaFacile.Application.ProductionMasterData.BomEngineering;

/// <summary>Validates <see cref="MassReplaceComponentCommand"/>.</summary>
public sealed class MassReplaceComponentCommandValidator : AbstractValidator<MassReplaceComponentCommand>
{
    /// <summary>Initializes a new instance of the <see cref="MassReplaceComponentCommandValidator"/> class.</summary>
    /// <param name="items">The items.</param>
    public MassReplaceComponentCommandValidator(IRepository<ManufacturingItem> items)
    {
        this.Check((command, failures) =>
        {
            _ = ContractRules.Filled(failures, "obsolete_item_id", command.ObsoleteItemId, Presence.Required);
            _ = ContractRules.Filled(failures, "substitute_item_id", command.SubstituteItemId, Presence.Required);
            ContractRules.Text(failures, "reason", command.Reason, Presence.Required, 1000);
            if (command.ObsoleteItemId.Value is { } obsolete && command.SubstituteItemId.Value == obsolete)
            {
                ContractRules.Add(failures, "substitute_item_id", "The substitute item id and obsolete item id must be different.");
            }
        });
        this.CheckLookups(async (command, failures, cancellationToken) =>
        {
            if (command.ObsoleteItemId.Value is { } obsolete && !await items.AnyAsync(i => i.Id == obsolete, cancellationToken).ConfigureAwait(false))
            {
                MasterDataRules.Invalid(failures, "obsolete_item_id");
            }

            if (command.SubstituteItemId.Value is { } substitute && !await items.AnyAsync(i => i.Id == substitute, cancellationToken).ConfigureAwait(false))
            {
                MasterDataRules.Invalid(failures, "substitute_item_id");
            }
        });
    }
}
