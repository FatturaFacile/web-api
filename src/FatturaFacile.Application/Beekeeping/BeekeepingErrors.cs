// <copyright file="BeekeepingErrors.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using FatturaFacile.Application.Exceptions;
using FatturaFacile.Domain.Exceptions;

namespace FatturaFacile.Application.Beekeeping;

/// <summary>
/// Factory methods for the beekeeping errors.
/// </summary>
public static class BeekeepingErrors
{
    /// <summary>The apiary does not exist.</summary>
    /// <returns>The exception to throw.</returns>
    public static EntityNotFoundException ApiaryNotFound() =>
        new("beekeeping_apiary_not_found", "The apiary does not exist.", parameters: null);

    /// <summary>The hive does not exist.</summary>
    /// <returns>The exception to throw.</returns>
    public static EntityNotFoundException HiveNotFound() =>
        new("beekeeping_hive_not_found", "The hive does not exist.", parameters: null);

    /// <summary>The apiary code is already taken in this tenant.</summary>
    /// <returns>The exception to throw.</returns>
    public static RequestValidationException ApiaryCodeTaken() =>
        RequestValidationException.ForField("code", "The code has already been taken.");

    /// <summary>The hive code is already taken in this tenant.</summary>
    /// <returns>The exception to throw.</returns>
    public static RequestValidationException HiveCodeTaken() =>
        RequestValidationException.ForField("code", "The code has already been taken.");

    /// <summary>The referenced apiary does not exist in this tenant.</summary>
    /// <returns>The exception to throw.</returns>
    public static RequestValidationException UnknownApiary() =>
        RequestValidationException.ForField("apiary_id", "The selected apiary id is invalid.");

    /// <summary>A referenced hive does not exist in this tenant.</summary>
    /// <returns>The exception to throw.</returns>
    public static RequestValidationException UnknownHive() =>
        RequestValidationException.ForField("hive_ids", "The selected hive ids are invalid.");

    /// <summary>An apiary with hives cannot be deleted.</summary>
    /// <returns>The exception to throw.</returns>
    public static BusinessRuleViolationException ApiaryHasHives() =>
        new("apiary_has_hives", "An apiary with hives cannot be deleted.");

    /// <summary>A batch inspection lacks the apiary or the hives.</summary>
    /// <returns>The exception to throw.</returns>
    public static BusinessRuleViolationException BatchInspectionIncomplete() =>
        new("batch_inspection_incomplete", "A batch inspection needs the apiary and its hives.");

    /// <summary>No honey super may be placed during the withdrawal period.</summary>
    /// <param name="hive">The hive code.</param>
    /// <param name="until">The end of the withdrawal.</param>
    /// <param name="product">The product code.</param>
    /// <returns>The exception to throw.</returns>
    public static BusinessRuleViolationException SupersBlocked(string hive, DateOnly until, string product) =>
        new(
            "supers_blocked_by_withdrawal",
            "Honey supers cannot be placed during the withdrawal period.",
            new Dictionary<string, object?>(StringComparer.Ordinal)
            {
                ["hive"] = hive,
                ["until"] = until.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture),
                ["product"] = product,
            });
}
