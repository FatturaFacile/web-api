// <copyright file="RtiScanDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.ReturnableItems;

/// <summary>A scanned unit and whether it may leave.</summary>
/// <param name="Unit">The unit.</param>
/// <param name="CanDispatch">The can dispatch.</param>
/// <param name="Block">The block.</param>
public sealed record RtiScanDto(RtiUnitDto Unit, bool CanDispatch, string? Block);
