// <copyright file="UpdateShelfLifeRuleCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Inventory.Shared;
using FatturaFacile.Domain.Crm;
using FatturaFacile.Domain.Inventory;
using FatturaFacile.Domain.Repositories;
using FluentValidation;

namespace FatturaFacile.Application.Inventory.ShelfLife;

/// <summary>
/// Validates <see cref="UpdateShelfLifeRuleCommand"/> (the legacy "StoreCustomerShelfLifeRuleRequest" on a change): the enforcement
/// mode and the reference date are "sometimes" fields, so they may be left out but not emptied.
/// </summary>
public sealed class UpdateShelfLifeRuleCommandValidator : AbstractValidator<UpdateShelfLifeRuleCommand>
{
    /// <summary>
    /// Initializes a new instance of the <see cref="UpdateShelfLifeRuleCommandValidator"/> class.
    /// </summary>
    /// <param name="contacts">The contacts.</param>
    /// <param name="items">The stock items.</param>
    /// <param name="categories">The stock item categories.</param>
    public UpdateShelfLifeRuleCommandValidator(IRepository<Contact> contacts, IRepository<StockItem> items, IRepository<StockItemCategory> categories)
    {
        this.NotNullWhenSent(c => c.EnforcementMode, "enforcement_mode", "a string");
        this.NotNullWhenSent(c => c.ReferenceDateType, "reference_date_type", "a string");
        this.AddFieldRules(contacts, items, categories);
    }
}
