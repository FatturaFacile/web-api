// <copyright file="RaiseNonConformanceCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Clm.Common;
using FatturaFacile.Application.ProductionMasterData.Common;
using FatturaFacile.Application.RecurringContracts.Common;
using FatturaFacile.Domain.Manufacturing;
using FatturaFacile.Domain.Repositories;
using FluentValidation;
using FluentValidation.Results;

namespace FatturaFacile.Application.ShopControl.Quality;

/// <summary>Checks <see cref="RaiseNonConformanceCommand"/>.</summary>
public sealed class RaiseNonConformanceCommandValidator : AbstractValidator<RaiseNonConformanceCommand>
{
    private static readonly string[] Severities = ["minor", "major", "critical"];

    /// <summary>Initializes a new instance of the <see cref="RaiseNonConformanceCommandValidator"/> class.</summary>
    /// <param name="orders">The production orders.</param>
    /// <param name="items">The items.</param>
    public RaiseNonConformanceCommandValidator(IRepository<ManufacturingProductionOrder> orders, IRepository<ManufacturingItem> items)
    {
        this.Check(Fields);
        this.CheckLookups(async (command, failures, cancellationToken) =>
        {
            if (command.ProductionOrderId.Value is { } orderId && await orders.GetByIdAsync(orderId, cancellationToken).ConfigureAwait(false) is null)
            {
                MasterDataRules.Invalid(failures, "production_order_id");
            }

            if (command.MfgItemId.Value is { } itemId && await items.GetByIdAsync(itemId, cancellationToken).ConfigureAwait(false) is null)
            {
                MasterDataRules.Invalid(failures, "mfg_item_id");
            }
        });
    }

    private static void Fields(RaiseNonConformanceCommand command, ICollection<ValidationFailure> failures)
    {
        ContractRules.OneOf(failures, "severity", command.Severity, Presence.Required, Severities);
        ContractRules.Text(failures, "defect_type", command.DefectType, Presence.Required, 100);
        ContractRules.Text(failures, "description", command.Description, Presence.Required, 5000);
        ContractRules.Amount(failures, "quantity", command.Quantity, Presence.Optional, 0m, MasterDataRules.MaxAmount);
    }
}
