// <copyright file="CmmsSparePartRules.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;
using FatturaFacile.Application.RecurringContracts.Common;
using FluentValidation.Results;

namespace FatturaFacile.Application.Cmms.SpareParts;

/// <summary>The input rules of a spare part.</summary>
public static class CmmsSparePartRules
{
    private const decimal Highest = 1_000_000_000m;

    /// <summary>Checks the fields.</summary>
    /// <param name="failures">The failures.</param>
    /// <param name="fields">The fields.</param>
    public static void Check(ICollection<ValidationFailure> failures, CmmsSparePartFields fields)
    {
        ArgumentNullException.ThrowIfNull(fields);
        Quantity(failures, "recommended_quantity", fields.RecommendedQuantity, exclusive: true);
        Quantity(failures, "reorder_point", fields.ReorderPoint, exclusive: false);
        Quantity(failures, "min_stock", fields.MinStock, exclusive: false);
        Quantity(failures, "safety_stock", fields.SafetyStock, exclusive: false);
        Quantity(failures, "reorder_quantity", fields.ReorderQuantity, exclusive: false);
        if (fields.LeadTimeDays.Value is < 0 or > 3650)
        {
            ContractRules.Add(failures, "lead_time_days", "The lead time days field must be between 0 and 3650.");
        }
    }

    private static void Quantity(ICollection<ValidationFailure> failures, string field, Optional<decimal?> value, bool exclusive) =>
        ContractRules.Amount(failures, field, value, Presence.RequiredWhenSent, 0m, Highest, exclusive);
}
