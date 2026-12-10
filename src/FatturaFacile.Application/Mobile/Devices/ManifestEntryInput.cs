// <copyright file="ManifestEntryInput.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Mobile.Devices;

/// <summary>
/// What the app reports to hold offline for one entity.
/// </summary>
/// <param name="EntityName">The entity.</param>
/// <param name="LastSyncedAt">When the entity was last synced; now when the app does not say.</param>
/// <param name="RecordCount">How many records the device holds.</param>
/// <param name="StorageBytes">How many bytes the device uses.</param>
public sealed record ManifestEntryInput(string? EntityName, DateTime? LastSyncedAt, int? RecordCount, long? StorageBytes);
