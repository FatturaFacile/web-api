// <copyright file="PickingWaveAction.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Wms.PickingWaves;

/// <summary>A step of a picking wave without a body.</summary>
public enum PickingWaveAction
{
    /// <summary>Offer it to the operators.</summary>
    Release = 0,

    /// <summary>Route it again.</summary>
    RecalculateRoute = 1,

    /// <summary>Cancel it.</summary>
    Cancel = 2,
}
