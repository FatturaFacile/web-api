// <copyright file="AdrValues.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Domain.DangerousGoods;

/// <summary>The closed value lists of the dangerous goods module.</summary>
public static class AdrValues
{
    /// <summary>The ADR transport threshold of the 1,000 point rule (ADR 1.1.3.6.4).</summary>
    public const decimal PointsThreshold = 1000m;

    /// <summary>The kilogram quantity basis.</summary>
    public const string Kilograms = "kg";

    /// <summary>The litre quantity basis.</summary>
    public const string Litres = "l";

    /// <summary>Gets the hazard classes.</summary>
    public static IReadOnlyList<string> HazardClasses { get; } = ["1", "2.1", "2.2", "2.3", "3", "4.1", "4.2", "4.3", "5.1", "5.2", "6.1", "6.2", "7", "8", "9"];

    /// <summary>Gets the packing groups.</summary>
    public static IReadOnlyList<string> PackingGroups { get; } = ["I", "II", "III"];

    /// <summary>Gets the document languages.</summary>
    public static IReadOnlyList<string> Languages { get; } = ["it", "de", "fr", "en"];

    /// <summary>Gets the signal words.</summary>
    public static IReadOnlyList<string> SignalWords { get; } = ["danger", "warning", "none"];

    /// <summary>Gets the tunnel restriction codes, the most restrictive first (ADR 1.9.5).</summary>
    public static IReadOnlyList<string> TunnelHierarchy { get; } = ["B", "B/C", "B/D", "B/E", "C", "C/D", "C/E", "D", "D/E", "E", "-"];

    /// <summary>Gets the tunnel categories.</summary>
    public static IReadOnlyList<string> TunnelCategories { get; } = ["A", "B", "C", "D", "E"];

    /// <summary>Gets the statuses of a safety data sheet delivery.</summary>
    public static IReadOnlyList<string> DeliveryStatuses { get; } = ["queued", "sent", "delivered", "bounced", "failed"];

    /// <summary>Gets the triggers of a safety data sheet delivery.</summary>
    public static IReadOnlyList<string> SdsTriggers { get; } = ["first_supply_ddt", "first_supply_invoice", "revision_update_12m", "manual_resend"];

    /// <summary>Gets the bases a quantity is measured in.</summary>
    public static IReadOnlyList<string> QuantityBases { get; } = [Kilograms, Litres];
}
