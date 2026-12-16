// <copyright file="SaveCoProductRuleCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Clm.Common;
using FatturaFacile.Application.ManufacturingCosting.Structure;
using FatturaFacile.Application.RecurringContracts.Common;
using FluentValidation;

namespace FatturaFacile.Application.ManufacturingCosting.Rules;

/// <summary>Validates <see cref="SaveCoProductRuleCommand"/>.</summary>
public sealed class SaveCoProductRuleCommandValidator : AbstractValidator<SaveCoProductRuleCommand>
{
    /// <summary>Initializes a new instance of the <see cref="SaveCoProductRuleCommandValidator"/> class.</summary>
    /// <param name="source">The production structure.</param>
    public SaveCoProductRuleCommandValidator(IProductionStructureSource source)
    {
        this.Check((command, failures) =>
        {
            _ = ContractRules.Filled(failures, "bom_id", command.BomId, Presence.Required);
            _ = ContractRules.Filled(failures, "product_item_id", command.ProductItemId, Presence.Required);
            CoProductRuleRules.Check(failures, command);
        });
        this.CheckLookups(async (command, failures, cancellationToken) =>
        {
            if (command.BomId.Value is { } bomId && !await source.BomExistsAsync(bomId, cancellationToken).ConfigureAwait(false))
            {
                ContractRules.Add(failures, "bom_id", "The selected bom id is invalid.");
            }

            if (command.ProductItemId.Value is { } itemId && await source.FindItemAsync(itemId, cancellationToken).ConfigureAwait(false) is null)
            {
                ContractRules.Add(failures, "product_item_id", "The selected product item id is invalid.");
            }
        });
    }
}
