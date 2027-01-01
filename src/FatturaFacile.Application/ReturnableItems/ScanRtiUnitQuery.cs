// <copyright file="ScanRtiUnitQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.ReturnableItems;

/// <summary>Reads a unit by its scanned code.</summary>
/// <param name="Code">The code.</param>
public sealed record ScanRtiUnitQuery(string Code) : IQuery<RtiScanDto>;
