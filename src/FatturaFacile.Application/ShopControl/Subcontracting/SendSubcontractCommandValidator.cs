// <copyright file="SendSubcontractCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using FatturaFacile.Application.Clm.Common;
using FatturaFacile.Application.ProductionMasterData.Common;
using FatturaFacile.Application.RecurringContracts.Common;
using FatturaFacile.Domain.Inventory;
using FatturaFacile.Domain.Repositories;
using FluentValidation;
using FluentValidation.Results;
using Contact = FatturaFacile.Domain.Crm.Contact;

namespace FatturaFacile.Application.ShopControl.Subcontracting;

/// <summary>Checks <see cref="SendSubcontractCommand"/>.</summary>
public sealed class SendSubcontractCommandValidator : AbstractValidator<SendSubcontractCommand>
{
    private const int MaxComponents = 500;

    /// <summary>Initializes a new instance of the <see cref="SendSubcontractCommandValidator"/> class.</summary>
    /// <param name="contacts">The contacts.</param>
    /// <param name="warehouses">The warehouses.</param>
    public SendSubcontractCommandValidator(IRepository<Contact> contacts, IRepository<Warehouse> warehouses)
    {
        this.Check(Fields);
        this.CheckLookups(async (command, failures, cancellationToken) =>
        {
            if (command.SubcontractorContactId.Value is { } contact && await contacts.GetByIdAsync(contact, cancellationToken).ConfigureAwait(false) is null)
            {
                MasterDataRules.Invalid(failures, "subcontractor_contact_id");
            }

            if (command.SubcontractWarehouseId.Value is { } destination && await warehouses.GetByIdAsync(destination, cancellationToken).ConfigureAwait(false) is null)
            {
                MasterDataRules.Invalid(failures, "subcontract_warehouse_id");
            }

            if (command.SourceWarehouseId.Value is { } source && await warehouses.GetByIdAsync(source, cancellationToken).ConfigureAwait(false) is null)
            {
                MasterDataRules.Invalid(failures, "source_warehouse_id");
            }
        });
    }

    private static void Fields(SendSubcontractCommand command, ICollection<ValidationFailure> failures)
    {
        _ = ContractRules.Filled(failures, "production_order_operation_id", command.ProductionOrderOperationId, Presence.Required);
        _ = ContractRules.Filled(failures, "subcontractor_contact_id", command.SubcontractorContactId, Presence.Required);
        _ = ContractRules.Filled(failures, "subcontract_warehouse_id", command.SubcontractWarehouseId, Presence.Required);
        ContractRules.Amount(failures, "quantity", command.Quantity, Presence.Required, 0m, MasterDataRules.MaxAmount, minExclusive: true);
        ContractRules.Amount(failures, "unit_cost", command.UnitCost, Presence.Optional, 0m, MasterDataRules.MaxAmount);
        ContractRules.Text(failures, "notes", command.Notes, Presence.Optional, 5000);
        CheckComponents(command.Components.Value, failures);
    }

    private static void CheckComponents(IReadOnlyList<SubcontractComponentInput>? components, ICollection<ValidationFailure> failures)
    {
        if (components is null)
        {
            return;
        }

        if (components.Count > MaxComponents)
        {
            MasterDataRules.Invalid(failures, "components");
            return;
        }

        for (var index = 0; index < components.Count; index++)
        {
            var prefix = string.Create(CultureInfo.InvariantCulture, $"components.{index}.");
            _ = ContractRules.Filled(failures, prefix + "line_id", components[index].LineId, Presence.Required);
            ContractRules.Amount(failures, prefix + "quantity", components[index].Quantity, Presence.Required, 0m, MasterDataRules.MaxAmount, minExclusive: true);
        }

        if (components.Select(c => c.LineId.Value).Distinct().Take(components.Count + 1).Count() != components.Count)
        {
            MasterDataRules.Invalid(failures, "components");
        }
    }
}
