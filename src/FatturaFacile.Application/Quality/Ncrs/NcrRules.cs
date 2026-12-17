// <copyright file="NcrRules.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;
using FatturaFacile.Application.RecurringContracts.Common;
using FluentValidation.Results;

namespace FatturaFacile.Application.Quality.Ncrs;

/// <summary>The field rules shared by the NCR commands.</summary>
public static class NcrRules
{
    /// <summary>The largest quantity.</summary>
    public const decimal MaxQuantity = 999_999_999m;

    /// <summary>The largest amount.</summary>
    public const decimal MaxAmount = 99_999_999_999m;

    /// <summary>Checks a currency code.</summary>
    /// <param name="failures">The failures.</param>
    /// <param name="code">The sent currency.</param>
    public static void Currency(ICollection<ValidationFailure> failures, Optional<string?> code)
    {
        ArgumentNullException.ThrowIfNull(failures);
        if (code.Value is { Length: not 3 })
        {
            ContractRules.Add(failures, "currency", "The currency field must be 3 characters.");
        }
    }

    /// <summary>Checks the cost components.</summary>
    /// <param name="failures">The failures.</param>
    /// <param name="sent">The costs of the request.</param>
    public static void Costs(ICollection<ValidationFailure> failures, NcrCostFields sent)
    {
        ArgumentNullException.ThrowIfNull(sent);
        ContractRules.Amount(failures, "scrap_cost", sent.ScrapCost, Presence.Optional, 0m, MaxAmount);
        ContractRules.Amount(failures, "rework_labor_cost", sent.ReworkLaborCost, Presence.Optional, 0m, MaxAmount);
        ContractRules.Amount(failures, "rework_material_cost", sent.ReworkMaterialCost, Presence.Optional, 0m, MaxAmount);
        ContractRules.Amount(failures, "admin_cost", sent.AdminCost, Presence.Optional, 0m, MaxAmount);
        ContractRules.Amount(failures, "return_cost", sent.ReturnCost, Presence.Optional, 0m, MaxAmount);
    }
}
