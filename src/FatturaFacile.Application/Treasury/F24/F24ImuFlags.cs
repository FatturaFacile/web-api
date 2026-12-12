// <copyright file="F24ImuFlags.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Treasury.F24;

/// <summary>The IMU flags of a line.</summary>
/// <param name="Ravvedimento">Late payment.</param>
/// <param name="ChangedProperties">Changed properties.</param>
/// <param name="Advance">Advance.</param>
/// <param name="Balance">Balance.</param>
/// <param name="PropertiesCount">The number of properties.</param>
/// <param name="Deduction">The deduction.</param>
public sealed record F24ImuFlags(
    bool? Ravvedimento,
    bool? ChangedProperties,
    bool? Advance,
    bool? Balance,
    int? PropertiesCount,
    decimal? Deduction);
