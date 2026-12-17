// <copyright file="MesShiftBreak.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.ManufacturingMes;

/// <summary>A break of the plant.</summary>
public sealed class MesShiftBreak
{
    /// <summary>Gets or sets the local start.</summary>
    public TimeOnly Start { get; set; }

    /// <summary>Gets or sets the length in minutes.</summary>
    public int Minutes { get; set; }
}
