// <copyright file="PosSyncMovementInput.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.PointOfSale;

/// <summary>A drawer movement queued while the till was offline.</summary>
/// <param name="ClientOfflineUuid">The client key.</param>
/// <param name="PosSessionId">The shift.</param>
/// <param name="Type">The type.</param>
/// <param name="Amount">The amount.</param>
/// <param name="Reason">The reason.</param>
/// <param name="Reference">The reference.</param>
/// <param name="OccurredAt">When.</param>
public sealed record PosSyncMovementInput(Guid? ClientOfflineUuid, Guid? PosSessionId, string? Type, decimal? Amount, string? Reason = null, string? Reference = null, DateTimeOffset? OccurredAt = null);
