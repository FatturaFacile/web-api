// <copyright file="CreateItemCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Clm.Common;
using FatturaFacile.Application.RecurringContracts.Common;
using FatturaFacile.Domain.Manufacturing;
using FatturaFacile.Domain.Repositories;
using FluentValidation;

namespace FatturaFacile.Application.ProductionMasterData.Items;

/// <summary>Validates a new item.</summary>
public sealed class CreateItemCommandValidator : AbstractValidator<CreateItemCommand>
{
    /// <summary>Initializes a new instance of the <see cref="CreateItemCommandValidator"/> class.</summary>
    /// <param name="items">The items.</param>
    /// <param name="references">The references.</param>
    public CreateItemCommandValidator(IRepository<ManufacturingItem> items, ItemReferences references)
    {
        this.Check((command, failures) =>
        {
            ContractRules.Text(failures, "item_code", command.ItemCode, Presence.Required, 50);
            ItemRules.Check(failures, command, creating: true);
        });
        this.CheckLookups(async (command, failures, cancellationToken) =>
        {
            if (command.ItemCode.Value is { } code && await items.AnyAsync(i => i.ItemCode == code, cancellationToken).ConfigureAwait(false))
            {
                ContractRules.Add(failures, "item_code", "The item code has already been taken.");
            }

            await references.CheckAsync(failures, command, cancellationToken).ConfigureAwait(false);
        });
    }
}
