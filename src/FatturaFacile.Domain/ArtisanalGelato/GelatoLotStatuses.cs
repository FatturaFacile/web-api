// <copyright file="GelatoLotStatuses.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Domain.ArtisanalGelato;

/// <summary>
/// Lifecycle statuses of a pasteurization or churning lot.
/// </summary>
public static class GelatoLotStatuses
{
    /// <summary>The lot is currently in progress.</summary>
    public const string InProgress = "in_progress";

    /// <summary>The lot has passed HACCP and been completed.</summary>
    public const string Completed = "completed";
}
