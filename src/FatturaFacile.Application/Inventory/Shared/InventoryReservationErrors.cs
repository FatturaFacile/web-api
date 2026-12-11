// <copyright file="InventoryReservationErrors.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Exceptions;

namespace FatturaFacile.Application.Inventory.Shared;

/// <summary>
/// The refusals of the stock reservations. The code of each error is also the suffix of its translation key "problems.{code}".
/// </summary>
public static class InventoryReservationErrors
{
    /// <summary>
    /// The code of the refusal of an expiry that is not in the future.
    /// </summary>
    public const string ExpiryNotInFuture = "inventory_reservation_expiry_not_in_future";

    /// <summary>
    /// Creates the refusal of an expiry that is not in the future.
    /// </summary>
    /// <returns>The error (422).</returns>
    public static FieldRuleViolationException ExpiryInPast() =>
        new(ExpiryNotInFuture, "expires_at", "The expires at field must be a date after now.");
}
