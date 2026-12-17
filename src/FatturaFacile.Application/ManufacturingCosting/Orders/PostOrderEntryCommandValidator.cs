// <copyright file="PostOrderEntryCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Clm.Common;
using FatturaFacile.Application.ManufacturingCosting.Common;
using FatturaFacile.Application.ManufacturingCosting.Structure;
using FatturaFacile.Application.RecurringContracts.Common;
using FluentValidation;

namespace FatturaFacile.Application.ManufacturingCosting.Orders;

/// <summary>Validates <see cref="PostOrderEntryCommand"/>.</summary>
public sealed class PostOrderEntryCommandValidator : AbstractValidator<PostOrderEntryCommand>
{
    private const decimal MaxAmount = 1_000_000_000m;

    /// <summary>Initializes a new instance of the <see cref="PostOrderEntryCommandValidator"/> class.</summary>
    /// <param name="structure">The production structure.</param>
    /// <param name="orders">The production orders.</param>
    public PostOrderEntryCommandValidator(IProductionStructureSource structure, IProductionOrderSource orders)
    {
        this.Check((command, failures) =>
        {
            var byProduct = string.Equals(command.EntryType.Value, LedgerContract.ByProductRecovery, StringComparison.Ordinal);
            var whenByProduct = byProduct ? Presence.Required : Presence.Optional;
            ContractRules.OneOf(failures, "entry_type", command.EntryType, Presence.Required, LedgerContract.ManualEntryTypes);
            ContractRules.Amount(failures, "amount", command.Amount, Presence.Required, 0m, MaxAmount, minExclusive: true);
            ContractRules.Amount(failures, "quantity", command.Quantity, whenByProduct, 0m, MaxAmount, minExclusive: byProduct);
            ContractRules.Amount(failures, "minutes", command.Minutes, Presence.Optional, 0m, 10_000_000m);
            ContractRules.Amount(failures, "standard_rate", command.StandardRate, Presence.Optional, 0m, MaxAmount);
            _ = ContractRules.Filled(failures, "mfg_item_id", command.MfgItemId, whenByProduct);
            ContractRules.Text(failures, "description", command.Description, Presence.Optional, 240);
        });
        this.CheckLookups(async (command, failures, cancellationToken) =>
        {
            if (command.MfgItemId.Value is { } itemId && await structure.FindItemAsync(itemId, cancellationToken).ConfigureAwait(false) is null)
            {
                ContractRules.Add(failures, "mfg_item_id", "The selected mfg item id is invalid.");
            }

            if (command.WorkCenterId.Value is { } centerId && (await orders.ListWorkCentersAsync([centerId], cancellationToken).ConfigureAwait(false)).Count == 0)
            {
                ContractRules.Add(failures, "work_center_id", "The selected work center id is invalid.");
            }
        });
    }
}
