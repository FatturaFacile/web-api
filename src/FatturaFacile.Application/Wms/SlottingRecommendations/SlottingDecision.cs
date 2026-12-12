// <copyright file="SlottingDecision.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Wms.SlottingRecommendations;

/// <summary>
/// What is decided about a pending slotting recommendation.
/// </summary>
public enum SlottingDecision
{
    /// <summary>The move is accepted and a task is created.</summary>
    Accept = 0,

    /// <summary>The move is rejected.</summary>
    Reject = 1,
}
