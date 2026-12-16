// <copyright file="UpdatePackingParcelCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using FatturaFacile.Application.Clm.Common;
using FatturaFacile.Application.RecurringContracts.Common;
using FluentValidation;

namespace FatturaFacile.Application.Wms.PackingWorkbench;

/// <summary>Validates <see cref="UpdatePackingParcelCommand"/>.</summary>
public sealed class UpdatePackingParcelCommandValidator : AbstractValidator<UpdatePackingParcelCommand>
{
    /// <summary>Initializes a new instance of the <see cref="UpdatePackingParcelCommandValidator"/> class.</summary>
    /// <param name="lookups">The checks that need the database.</param>
    public UpdatePackingParcelCommandValidator(PackingLookups lookups)
    {
        ArgumentNullException.ThrowIfNull(lookups);
        this.Check((command, failures) =>
        {
            var change = command.Change;
            ContractRules.Text(failures, "packaging_type_code", change.PackagingTypeCode, Presence.Optional, 40);
            ContractRules.Amount(failures, "length_cm", change.LengthCm, Presence.Optional, 0m, PackingWorkbenchRules.MaxDimension, minExclusive: true);
            ContractRules.Amount(failures, "width_cm", change.WidthCm, Presence.Optional, 0m, PackingWorkbenchRules.MaxDimension, minExclusive: true);
            ContractRules.Amount(failures, "height_cm", change.HeightCm, Presence.Optional, 0m, PackingWorkbenchRules.MaxDimension, minExclusive: true);
            if (change.Items.Value is not { } items)
            {
                return;
            }

            if (items.Count > PackingWorkbenchRules.MaxParcelItems)
            {
                ContractRules.Add(failures, "items", "The items field must not have more than 500 items.");
            }

            for (var index = 0; index < items.Count; index++)
            {
                var prefix = string.Create(CultureInfo.InvariantCulture, $"items.{index}.");
                _ = ContractRules.Filled(failures, prefix + "sales_order_line_id", items[index].SalesOrderLineId, Presence.Required);
                ContractRules.Amount(failures, prefix + "quantity", items[index].Quantity, Presence.Required, 0m, PackingWorkbenchRules.MaxQuantity, minExclusive: true);
            }
        });
        this.CheckLookups(async (command, failures, cancellationToken) =>
        {
            await lookups.CheckPackagingAsync(failures, command.Change.PackagingTypeCode, cancellationToken).ConfigureAwait(false);
            await lookups.CheckLotsAsync(failures, command.Change.Items, cancellationToken).ConfigureAwait(false);
        });
    }
}
