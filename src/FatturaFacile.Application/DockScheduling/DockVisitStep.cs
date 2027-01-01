// <copyright file="DockVisitStep.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.DockScheduling;

/// <summary>A step of a truck visit.</summary>
public enum DockVisitStep
{
    /// <summary>The loading or unloading starts.</summary>
    Start = 0,

    /// <summary>The loading or unloading ends.</summary>
    Complete = 1,

    /// <summary>The truck leaves.</summary>
    GateExit = 2,
}
