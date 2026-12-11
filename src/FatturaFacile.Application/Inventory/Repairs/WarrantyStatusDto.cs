// <copyright file="WarrantyStatusDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Inventory.Repairs;

/// <summary>
/// The warranty status of a serial number on a day.
/// </summary>
/// <param name="Status">"none", "not_started", "expired" or "active".</param>
/// <param name="DaysLeft">The days the warranty still covers, when it is active or expired.</param>
public sealed record WarrantyStatusDto(string Status, int? DaysLeft);
