// <copyright file="ScanAutoResolutionDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Wms.Scanning.Sync;

/// <summary>
/// How a conflict policy closed a refused event.
/// </summary>
/// <param name="Policy">The policy.</param>
/// <param name="Note">The note.</param>
/// <param name="ConflictCode">The refusal it closed.</param>
public sealed record ScanAutoResolutionDto(string Policy, string Note, string? ConflictCode);
