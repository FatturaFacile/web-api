// <copyright file="CreateShelfLifeRuleCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Inventory.Shared;
using FatturaFacile.Domain.Crm;
using FatturaFacile.Domain.Inventory;
using FatturaFacile.Domain.Repositories;
using FluentValidation;

namespace FatturaFacile.Application.Inventory.ShelfLife;

/// <summary>
/// Validates <see cref="CreateShelfLifeRuleCommand"/> (the legacy "StoreCustomerShelfLifeRuleRequest" on creation).
/// </summary>
public sealed class CreateShelfLifeRuleCommandValidator : AbstractValidator<CreateShelfLifeRuleCommand>
{
    /// <summary>
    /// Initializes a new instance of the <see cref="CreateShelfLifeRuleCommandValidator"/> class.
    /// </summary>
    /// <param name="contacts">The contacts.</param>
    /// <param name="items">The stock items.</param>
    /// <param name="categories">The stock item categories.</param>
    public CreateShelfLifeRuleCommandValidator(IRepository<Contact> contacts, IRepository<StockItem> items, IRepository<StockItemCategory> categories)
    {
        _ = RuleFor(c => c.CustomerId.Value)
            .Must((command, customer) => customer is not null || command.SalesChannel.Value is not null)
            .WithMessage(InventoryShelfLifeErrors.CustomerRequiredMessage)
            .OverridePropertyName("customer_id");
        _ = RuleFor(c => c.SalesChannel.Value)
            .Must((command, channel) => channel is not null || command.CustomerId.Value is not null)
            .WithMessage(InventoryShelfLifeErrors.ChannelRequiredMessage)
            .OverridePropertyName("sales_channel");
        _ = RuleFor(c => c.MinResidualDays.Value)
            .Must((command, days) => days is not null || command.MinResidualPercent.Value is not null)
            .WithMessage(InventoryShelfLifeErrors.DaysRequiredMessage)
            .OverridePropertyName("min_residual_days");
        _ = RuleFor(c => c.MinResidualPercent.Value)
            .Must((command, percent) => percent is not null || command.MinResidualDays.Value is not null)
            .WithMessage(InventoryShelfLifeErrors.PercentRequiredMessage)
            .OverridePropertyName("min_residual_percent");
        this.Required(c => c.EnforcementMode.Value, "enforcement_mode");
        this.Required(c => c.ReferenceDateType.Value, "reference_date_type");
        this.AddFieldRules(contacts, items, categories);
    }
}
