// <copyright file="MobileSyncRow.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Mobile.Sync;

/// <summary>
/// A record of the delta sync, deleted or not.
/// </summary>
/// <param name="Id">The record.</param>
/// <param name="UpdatedAt">When it was last changed (UTC), a deletion included.</param>
/// <param name="IsDeleted">Whether the record was deleted.</param>
/// <param name="Fields">The fields sent to the device, with snake_case keys; secrets are never part of them.</param>
public sealed record MobileSyncRow(Guid Id, DateTime UpdatedAt, bool IsDeleted, IReadOnlyDictionary<string, object?> Fields);
