// <copyright file="SplitLoadUnitCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using FatturaFacile.Application.Clm.Common;
using FatturaFacile.Application.RecurringContracts.Common;
using FatturaFacile.Domain.Wms;
using FluentValidation;

namespace FatturaFacile.Application.Wms.LoadUnits;

/// <summary>
/// Validates a split.
/// </summary>
public sealed class SplitLoadUnitCommandValidator : AbstractValidator<SplitLoadUnitCommand>
{
    /// <summary>The most lines one split moves.</summary>
    public const int MaxLines = 200;

    /// <summary>
    /// Initializes a new instance of the <see cref="SplitLoadUnitCommandValidator"/> class.
    /// </summary>
    /// <param name="lookups">The reference checks of unit content.</param>
    public SplitLoadUnitCommandValidator(LoadUnitContentLookups lookups)
    {
        ArgumentNullException.ThrowIfNull(lookups);
        this.Check((command, failures) =>
        {
            ContractRules.OneOf(failures, "container_type", command.ContainerType, Presence.Optional, WmsContainerTypes.All);
            var lines = command.Lines.Value;
            if (lines is null || lines.Count is 0 or > MaxLines)
            {
                ContractRules.Add(failures, "lines", $"The lines field must have between 1 and {MaxLines.ToString(CultureInfo.InvariantCulture)} items.");
                return;
            }

            for (var index = 0; index < lines.Count; index++)
            {
                var prefix = "lines." + index.ToString(CultureInfo.InvariantCulture) + ".";
                _ = ContractRules.Filled(failures, prefix + "stock_item_id", lines[index].StockItemId, Presence.Required);
                ContractRules.Amount(failures, prefix + "quantity", lines[index].Quantity, Presence.Required, min: 0m, max: null, minExclusive: true);
            }
        });
        this.CheckLookups(async (command, failures, cancellationToken) =>
        {
            foreach (var line in command.Lines.Value?.Take(MaxLines) ?? [])
            {
                await lookups.CheckReferencesAsync(failures, line.StockItemId, line.LotId, cancellationToken).ConfigureAwait(false);
            }
        });
    }
}
