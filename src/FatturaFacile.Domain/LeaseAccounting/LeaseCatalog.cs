// <copyright file="LeaseCatalog.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Domain.LeaseAccounting;

/// <summary>The closed vocabularies and limits of the lease accounting module (Laravel constants and "config/leases.php").</summary>
public static class LeaseCatalog
{
    /// <summary>The status of a lease being drafted.</summary>
    public const string Draft = "draft";

    /// <summary>The status of a measured (or expensed) lease in force.</summary>
    public const string Active = "active";

    /// <summary>The status of a lease whose last period was posted.</summary>
    public const string Expired = "expired";

    /// <summary>The status of a cancelled draft.</summary>
    public const string Cancelled = "cancelled";

    /// <summary>The status of the schedule version in force.</summary>
    public const string CurrentVersion = "current";

    /// <summary>The status of a replaced version or schedule row.</summary>
    public const string Superseded = "superseded";

    /// <summary>The status of a schedule row that was not posted.</summary>
    public const string Scheduled = "scheduled";

    /// <summary>The status of a posted schedule row.</summary>
    public const string Posted = "posted";

    /// <summary>The reason of the first measurement.</summary>
    public const string InitialReason = "initial";

    /// <summary>The reason of a change of the contract.</summary>
    public const string Modification = "modification";

    /// <summary>The reason of a change of the index the payments follow.</summary>
    public const string IndexChange = "index_change";

    /// <summary>The reason of a new assessment of the term.</summary>
    public const string Reassessment = "reassessment";

    /// <summary>No recognition exemption.</summary>
    public const string NoExemption = "none";

    /// <summary>The short-term exemption.</summary>
    public const string ShortTerm = "short_term";

    /// <summary>The low-value exemption.</summary>
    public const string LowValue = "low_value";

    /// <summary>Payments at the start of the period.</summary>
    public const string Advance = "advance";

    /// <summary>Payments at the end of the period.</summary>
    public const string Arrears = "arrears";

    /// <summary>No escalation of the payments.</summary>
    public const string NoEscalation = "none";

    /// <summary>A known annual step-up of the payments.</summary>
    public const string FixedEscalation = "fixed";

    /// <summary>The longest lease measured: the schedule has one row per month.</summary>
    public const int MaxTermMonths = 600;

    /// <summary>The longest lease that can elect the short-term exemption.</summary>
    public const int ShortTermMaxMonths = 12;

    /// <summary>The value of a new asset up to which the low-value exemption can be elected, in either currency.</summary>
    public const decimal LowValueThreshold = 5000m;

    /// <summary>Gets the asset classes.</summary>
    public static IReadOnlyList<string> AssetClasses { get; } = ["real_estate", "vehicles", "machinery", "it_equipment", "other"];

    /// <summary>Gets the accounting standards recorded for disclosure.</summary>
    public static IReadOnlyList<string> Standards { get; } = ["ifrs16", "oic", "swiss_gaap_fer"];

    /// <summary>Gets the currencies a lease can be written in.</summary>
    public static IReadOnlyList<string> Currencies { get; } = ["EUR", "CHF"];

    /// <summary>Gets the payment frequencies.</summary>
    public static IReadOnlyList<string> Frequencies { get; } = ["monthly", "quarterly", "semiannual", "annual"];

    /// <summary>Gets the payment timings.</summary>
    public static IReadOnlyList<string> Timings { get; } = [Advance, Arrears];

    /// <summary>Gets the escalation types.</summary>
    public static IReadOnlyList<string> EscalationTypes { get; } = [NoEscalation, FixedEscalation, "index"];

    /// <summary>Gets the recognition exemptions.</summary>
    public static IReadOnlyList<string> Exemptions { get; } = [NoExemption, ShortTerm, LowValue];

    /// <summary>Gets the reasons a remeasurement can have.</summary>
    public static IReadOnlyList<string> RemeasurementReasons { get; } = [Modification, IndexChange, Reassessment];

    /// <summary>Gets the months between two payments of a frequency.</summary>
    /// <param name="frequency">The payment frequency.</param>
    /// <returns>1, 3, 6 or 12; 1 for an unknown frequency.</returns>
    public static int FrequencyMonths(string frequency) => frequency switch
    {
        "quarterly" => 3,
        "semiannual" => 6,
        "annual" => 12,
        _ => 1,
    };
}
