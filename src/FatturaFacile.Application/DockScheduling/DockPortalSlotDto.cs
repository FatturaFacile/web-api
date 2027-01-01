// <copyright file="DockPortalSlotDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.DockScheduling;

/// <summary>A slot offered to the carrier.</summary>
/// <param name="DockId">The dock id.</param>
/// <param name="DockCode">The dock code.</param>
/// <param name="Start">The start.</param>
/// <param name="End">The end.</param>
public sealed record DockPortalSlotDto(
    Guid DockId, string DockCode, DateTime Start, DateTime End);
