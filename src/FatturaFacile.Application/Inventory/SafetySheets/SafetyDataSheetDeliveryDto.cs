// <copyright file="SafetyDataSheetDeliveryDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Inventory;

namespace FatturaFacile.Application.Inventory.SafetySheets;

/// <summary>
/// What happened to a safety data sheet revision on a delivery note (the legacy "SafetyDataSheetDelivery" with its version).
/// </summary>
/// <param name="Id">The record.</param>
/// <param name="DeliveryNoteId">The delivery note.</param>
/// <param name="SafetyDataSheetVersionId">The sheet revision.</param>
/// <param name="ContactId">The customer.</param>
/// <param name="Email">The address the mail went to.</param>
/// <param name="Status">"sent", "skipped" or "failed".</param>
/// <param name="Error">Why the revision was skipped or failed.</param>
/// <param name="SentAt">When the revision was sent (UTC).</param>
/// <param name="Version">The revision, if it still exists.</param>
public sealed record SafetyDataSheetDeliveryDto(
    Guid Id,
    Guid DeliveryNoteId,
    Guid SafetyDataSheetVersionId,
    Guid ContactId,
    string? Email,
    string Status,
    string? Error,
    DateTime? SentAt,
    SafetyDataSheetVersionDto? Version)
{
    /// <summary>
    /// Describes a delivery record.
    /// </summary>
    /// <param name="delivery">The record.</param>
    /// <param name="version">The revision it refers to.</param>
    /// <returns>The description.</returns>
    public static SafetyDataSheetDeliveryDto From(SafetyDataSheetDelivery delivery, SafetyDataSheetVersion? version)
    {
        ArgumentNullException.ThrowIfNull(delivery);
        return new SafetyDataSheetDeliveryDto(
            delivery.Id,
            delivery.DeliveryNoteId,
            delivery.SafetyDataSheetVersionId,
            delivery.ContactId,
            delivery.Email,
            delivery.Status,
            delivery.Error,
            delivery.SentAt,
            version is null ? null : SafetyDataSheetVersionDto.From(version));
    }
}
