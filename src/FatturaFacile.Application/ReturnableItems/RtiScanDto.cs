// <copyright file="RtiScanDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.ReturnableItems;

/// <summary>A scanned unit and whether it may leave.</summary>
public sealed record RtiScanDto(RtiUnitDto Unit, bool CanDispatch, string? Block);
