// <copyright file="WmsVlmRequestTypes.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Domain.Wms;

/// <summary>
/// What the lift is asked to do with a tray (Laravel "VlmRequestType").
/// </summary>
public static class WmsVlmRequestTypes
{
    /// <summary>Bring the tray to the bay for a pick.</summary>
    public const string Pick = "pick";

    /// <summary>Bring the tray to the bay for a put-away.</summary>
    public const string PutAway = "put_away";

    /// <summary>Bring the tray to the bay for a count.</summary>
    public const string Inventory = "inventory";

    /// <summary>Gets every accepted value.</summary>
    public static IReadOnlyList<string> All { get; } = [Pick, PutAway, Inventory];
}
