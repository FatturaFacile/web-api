// <copyright file="PosSyncMovementResultDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.PointOfSale;

/// <summary>The outcome of one queued drawer movement.</summary>
/// <param name="ClientOfflineUuid">The client key.</param>
/// <param name="Status">The outcome.</param>
/// <param name="Id">The movement.</param>
/// <param name="Code">Why it was refused.</param>
/// <param name="Message">The translated reason.</param>
public sealed record PosSyncMovementResultDto(Guid ClientOfflineUuid, string Status, Guid? Id = null, string? Code = null, string? Message = null);
