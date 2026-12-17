// <copyright file="ConsumeMaterialCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Clm.Common;
using FatturaFacile.Application.ProductionMasterData.Common;
using FatturaFacile.Application.RecurringContracts.Common;
using FatturaFacile.Domain.Manufacturing;
using FatturaFacile.Domain.Repositories;
using FluentValidation;

namespace FatturaFacile.Application.ShopFloor.Mes;

/// <summary>Validates <see cref="ConsumeMaterialCommand"/>.</summary>
public sealed class ConsumeMaterialCommandValidator : AbstractValidator<ConsumeMaterialCommand>
{
    /// <summary>Initializes a new instance of the <see cref="ConsumeMaterialCommandValidator"/> class.</summary>
    /// <param name="items">The items.</param>
    public ConsumeMaterialCommandValidator(IRepository<ManufacturingItem> items)
    {
        this.Check<ConsumeMaterialCommand>((command, failures) =>
        {
            MesCommandRules.Check(command, failures);
            _ = ContractRules.Filled(failures, "mfg_item_id", command.MfgItemId, Presence.Required);
            ContractRules.Amount(failures, "quantity", command.Quantity, Presence.Required, 0m, MasterDataRules.MaxAmount, minExclusive: true);
            ContractRules.Text(failures, "lot_code", command.LotCode, Presence.Optional, 64);
        });
        this.CheckLookups<ConsumeMaterialCommand>(async (command, failures, cancellationToken) =>
        {
            if (command.MfgItemId.Value is { } itemId && !await items.AnyAsync(i => i.Id == itemId, cancellationToken).ConfigureAwait(false))
            {
                MasterDataRules.Invalid(failures, "mfg_item_id");
            }
        });
    }
}
