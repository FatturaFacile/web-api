// <copyright file="UpdateValuationCategoryCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Inventory.Shared;
using FatturaFacile.Domain.Ledger;
using FatturaFacile.Domain.Repositories;
using FluentValidation;

namespace FatturaFacile.Application.Inventory.Valuation;

/// <summary>
/// Validates <see cref="UpdateValuationCategoryCommand"/> (the legacy "UpdateCategoryValuationRequest").
/// </summary>
public sealed class UpdateValuationCategoryCommandValidator : AbstractValidator<UpdateValuationCategoryCommand>
{
    /// <summary>
    /// Initializes a new instance of the <see cref="UpdateValuationCategoryCommandValidator"/> class.
    /// </summary>
    /// <param name="accounts">The ledger accounts.</param>
    public UpdateValuationCategoryCommandValidator(IRepository<LedgerAccount> accounts)
    {
        this.Required(c => c.ValuationMethod.Value, "valuation_method");
        this.OneOf(c => c.ValuationMethod.Value, "valuation_method", ValuationMethods.AcceptedInputs);
        this.Exists(c => c.InventoryAccountId.Value, "inventory_account_id", accounts);
        this.Exists(c => c.CogsAccountId.Value, "cogs_account_id", accounts);
        this.Exists(c => c.PpvAccountId.Value, "ppv_account_id", accounts);
        this.Exists(c => c.LandedCostClearingAccountId.Value, "landed_cost_clearing_account_id", accounts);
    }
}
