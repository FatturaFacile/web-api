// <copyright file="RmaSettlementRules.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using FatturaFacile.Application.Messaging;
using FatturaFacile.Application.RecurringContracts.Common;
using FatturaFacile.Domain.RmaEngine;
using FluentValidation.Results;

namespace FatturaFacile.Application.RmaEngine.Settlement;

/// <summary>
/// The rules of the "resolutions" of a settlement or a settlement preview (Laravel "SettleRmaRequest").
/// </summary>
public static class RmaSettlementRules
{
    /// <summary>The maximum number of resolutions.</summary>
    public const int MaxResolutions = 200;

    /// <summary>
    /// Checks the resolutions.
    /// </summary>
    /// <param name="failures">The failures to add to.</param>
    /// <param name="resolutions">The resolutions.</param>
    public static void Check(ICollection<ValidationFailure> failures, Optional<IReadOnlyList<RmaSettlementLineInput>?> resolutions)
    {
        ArgumentNullException.ThrowIfNull(failures);
        if (resolutions.Value is not { } rows)
        {
            return;
        }

        if (rows.Count > MaxResolutions)
        {
            ContractRules.Add(failures, "resolutions", $"The resolutions field must not have more than {MaxResolutions.ToString(CultureInfo.InvariantCulture)} items.");
            return;
        }

        for (var index = 0; index < rows.Count; index++)
        {
            var prefix = "resolutions." + index.ToString(CultureInfo.InvariantCulture) + ".";
            _ = ContractRules.Filled(failures, prefix + "line_id", rows[index].LineId, Presence.Required);
            ContractRules.OneOf(failures, prefix + "financial_resolution", rows[index].FinancialResolution, Presence.Required, RmaEngineResolutions.All);
            ContractRules.Amount(failures, prefix + "restocking_fee_percent", rows[index].RestockingFeePercent, Presence.Optional, 0m, 100m);
            _ = ContractRules.Filled(failures, prefix + "replacement_product_id", rows[index].ReplacementProductId, Presence.Optional);
        }
    }
}
