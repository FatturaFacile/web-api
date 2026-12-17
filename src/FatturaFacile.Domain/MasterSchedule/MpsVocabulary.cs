// <copyright file="MpsVocabulary.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Domain.MasterSchedule;

/// <summary>The codes of the master production schedule.</summary>
public static class MpsVocabulary
{
    /// <summary>One bucket per day.</summary>
    public const string Daily = "Daily";

    /// <summary>One bucket per week.</summary>
    public const string Weekly = "Weekly";

    /// <summary>One bucket per month.</summary>
    public const string Monthly = "Monthly";

    /// <summary>Frozen time fence zone.</summary>
    public const string Frozen = "Frozen";

    /// <summary>Slushy time fence zone.</summary>
    public const string Slushy = "Slushy";

    /// <summary>Liquid time fence zone.</summary>
    public const string Liquid = "Liquid";

    /// <summary>Net demand is the larger of forecast and orders.</summary>
    public const string MaxOfForecastOrActual = "MaxOfForecastOrActual";

    /// <summary>Net demand is forecast plus orders.</summary>
    public const string ForecastPlusActual = "ForecastPlusActual";

    /// <summary>Orders consume the forecast of the neighbouring buckets.</summary>
    public const string BackwardForward = "BackwardForwardForecastConsumption";

    /// <summary>The receipt covers the shortfall.</summary>
    public const string LotForLot = "LotForLot";

    /// <summary>Whole multiples of a fixed quantity.</summary>
    public const string FixedOrderQty = "FixedOrderQty";

    /// <summary>Whole multiples of the economic order quantity.</summary>
    public const string EconomicOrderQty = "EconomicOrderQty_EOQ";

    /// <summary>The receipt covers several buckets.</summary>
    public const string PeriodOrderQty = "PeriodOrderQty";

    /// <summary>Item schedule being edited.</summary>
    public const string Draft = "Draft";

    /// <summary>Item schedule validated.</summary>
    public const string Validated = "Validated";

    /// <summary>Item schedule released to MRP.</summary>
    public const string ReleasedToMrp = "ReleasedToMrp";

    /// <summary>Forecast first, quotas where it is missing.</summary>
    public const string SourceAuto = "Auto";

    /// <summary>Forecast only.</summary>
    public const string SourceForecast = "AiForecast";

    /// <summary>Sales targets only.</summary>
    public const string SourceQuota = "SalesQuota";

    /// <summary>Edit of the confirmed receipt.</summary>
    public const string FieldReceipt = "confirmed_mps_receipt_qty";

    /// <summary>Edit of the forecast.</summary>
    public const string FieldForecast = "forecast_demand_qty";

    /// <summary>Edit of the manual lock.</summary>
    public const string FieldLock = "is_manually_locked";

    /// <summary>Warning of an edit in the slushy zone.</summary>
    public const string WarningSlushy = "slushy_zone_capacity_check";

    /// <summary>Warning of an override of a frozen bucket.</summary>
    public const string WarningOverride = "frozen_zone_management_override";

    /// <summary>Gets the bucket granularities.</summary>
    public static IReadOnlyList<string> Granularities { get; } = [Daily, Weekly, Monthly];

    /// <summary>Gets the consumption rules.</summary>
    public static IReadOnlyList<string> Rules { get; } = [MaxOfForecastOrActual, ForecastPlusActual, BackwardForward];

    /// <summary>Gets the lot sizing policies.</summary>
    public static IReadOnlyList<string> Policies { get; } = [LotForLot, FixedOrderQty, EconomicOrderQty, PeriodOrderQty];

    /// <summary>Gets the demand sources of an import.</summary>
    public static IReadOnlyList<string> Sources { get; } = [SourceAuto, SourceForecast, SourceQuota];

    /// <summary>Gets the editable cells.</summary>
    public static IReadOnlyList<string> Fields { get; } = [FieldReceipt, FieldForecast, FieldLock];
}
