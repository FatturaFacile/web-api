// <copyright file="CountRecord.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Inventory.Counts;

/// <summary>
/// One quantity found by a counter on one line of a count.
/// </summary>
/// <param name="LineId">The line.</param>
/// <param name="Quantity">The quantity found.</param>
/// <param name="ClientEntryId">The id the offline client gave to the entry: a resend with a known id changes nothing.</param>
/// <param name="Notes">The notes.</param>
/// <param name="DeviceId">The device that recorded the count.</param>
public sealed record CountRecord(Guid LineId, decimal Quantity, Guid? ClientEntryId, string? Notes, string? DeviceId);
