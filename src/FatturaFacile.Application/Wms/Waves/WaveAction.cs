// <copyright file="WaveAction.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Wms.Waves;

/// <summary>
/// The steps in the life of a WMS wave.
/// </summary>
public enum WaveAction
{
    /// <summary>The planned wave goes to the floor.</summary>
    Release = 0,

    /// <summary>The released wave is done.</summary>
    Complete = 1,

    /// <summary>The wave is cancelled and its tasks are freed.</summary>
    Cancel = 2,
}
