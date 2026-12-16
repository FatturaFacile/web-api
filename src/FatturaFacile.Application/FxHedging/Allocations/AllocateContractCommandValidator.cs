// <copyright file="AllocateContractCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Clm.Common;
using FatturaFacile.Application.RecurringContracts.Common;
using FatturaFacile.Domain.FxHedging;
using FluentValidation;

namespace FatturaFacile.Application.FxHedging.Allocations;

/// <summary>Validates <see cref="AllocateContractCommand"/>.</summary>
public sealed class AllocateContractCommandValidator : AbstractValidator<AllocateContractCommand>
{
    /// <summary>Initializes a new instance of the <see cref="AllocateContractCommandValidator"/> class.</summary>
    public AllocateContractCommandValidator()
    {
        this.Check((command, failures) =>
        {
            ContractRules.OneOf(failures, "item_type", command.ItemType, Presence.Required, FxCommercialItemTypes.All);
            _ = ContractRules.Filled(failures, "item_id", command.ItemId, Presence.Required);
            ContractRules.Amount(failures, "allocated_amount", command.AllocatedAmount, Presence.Required, min: 0m, max: null, minExclusive: true);
        });
    }
}
