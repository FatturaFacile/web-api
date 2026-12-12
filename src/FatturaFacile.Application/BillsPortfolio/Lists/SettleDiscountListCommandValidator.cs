// <copyright file="SettleDiscountListCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Clm.Common;
using FatturaFacile.Application.RecurringContracts.Common;
using FatturaFacile.Domain.BillsPortfolio;
using FatturaFacile.Domain.Repositories;
using FluentValidation;

namespace FatturaFacile.Application.BillsPortfolio.Lists;

/// <summary>Validates <see cref="SettleDiscountListCommand"/>.</summary>
public sealed class SettleDiscountListCommandValidator : AbstractValidator<SettleDiscountListCommand>
{
    private const int MaxEffects = 500;

    /// <summary>Initializes a new instance of the <see cref="SettleDiscountListCommandValidator"/> class.</summary>
    /// <param name="effects">The effects.</param>
    public SettleDiscountListCommandValidator(IRepository<PortfolioEffect> effects)
    {
        this.Check((command, failures) =>
        {
            var ids = command.EffectIds.Value ?? [];
            if (ids.Count > MaxEffects)
            {
                ContractRules.Add(failures, "effect_ids", "The effect ids field must not have more than 500 items.");
            }

            DiscountListRules.CheckIds(failures, ids);
        });
        this.CheckLookups((command, failures, cancellationToken) =>
            DiscountListRules.CheckEffectsAsync(failures, command.EffectIds.Value ?? [], effects, cancellationToken));
    }
}
