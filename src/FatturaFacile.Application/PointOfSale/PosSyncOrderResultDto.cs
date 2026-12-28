// <copyright file="PosSyncOrderResultDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.PointOfSale;

/// <summary>The outcome of one queued sale.</summary>
/// <param name="ClientOfflineUuid">The client key.</param>
/// <param name="Status">The outcome.</param>
/// <param name="OrderId">The order.</param>
/// <param name="OrderNumber">Its number.</param>
/// <param name="Conflicts">The things to look at.</param>
/// <param name="Code">Why it was refused.</param>
/// <param name="Message">The translated reason.</param>
public sealed record PosSyncOrderResultDto(
    Guid ClientOfflineUuid,
    string Status,
    Guid? OrderId = null,
    string? OrderNumber = null,
    IReadOnlyList<PosConflictDto>? Conflicts = null,
    string? Code = null,
    string? Message = null);
