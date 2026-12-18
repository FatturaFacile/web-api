// <copyright file="CheckPoBudgetCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Clm.Common;
using FatturaFacile.Application.RecurringContracts.Common;
using FatturaFacile.Domain.ProjectManagement;
using FluentValidation;

namespace FatturaFacile.Application.ProjectManagement.ControlTower;

/// <summary>Validates <see cref="CheckPoBudgetCommand"/>.</summary>
public sealed class CheckPoBudgetCommandValidator : AbstractValidator<CheckPoBudgetCommand>
{
    /// <summary>Initializes a new instance of the <see cref="CheckPoBudgetCommandValidator"/> class.</summary>
    public CheckPoBudgetCommandValidator()
    {
        this.Check((command, failures) =>
        {
            _ = ContractRules.Filled(failures, "wbs_node_id", command.WbsNodeId, Presence.Required);
            _ = ContractRules.Filled(failures, "purchase_order_id", command.PurchaseOrderId, Presence.Required);
            ContractRules.OneOf(failures, "cost_category", command.CostCategory, Presence.Required, PrjLedgerVocabulary.TowerCategories);
            ContractRules.Amount(failures, "amount", command.Amount, Presence.Required, min: 0m, max: null);
        });
    }
}
