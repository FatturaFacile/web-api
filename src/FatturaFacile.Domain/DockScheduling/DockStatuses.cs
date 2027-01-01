// <copyright file="DockStatuses.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Domain.DockScheduling;

/// <summary>The enumeration values of the dock scheduling contract.</summary>
public static class DockStatuses
{
    /// <summary>The pending carrier value.</summary>
    public const string PendingCarrier = "pending_carrier";

    /// <summary>The confirmed value.</summary>
    public const string Confirmed = "confirmed";

    /// <summary>The checked in value.</summary>
    public const string CheckedIn = "checked_in";

    /// <summary>The in yard queue value.</summary>
    public const string InYardQueue = "in_yard_queue";

    /// <summary>The called to dock value.</summary>
    public const string CalledToDock = "called_to_dock";

    /// <summary>The loading unloading value.</summary>
    public const string LoadingUnloading = "loading_unloading";

    /// <summary>The completed value.</summary>
    public const string Completed = "completed";

    /// <summary>The no show value.</summary>
    public const string NoShow = "no_show";

    /// <summary>The cancelled value.</summary>
    public const string Cancelled = "cancelled";

    /// <summary>The manual value.</summary>
    public const string Manual = "manual";

    /// <summary>The purchase order value.</summary>
    public const string PurchaseOrder = "purchase_order";

    /// <summary>The hydraulic ramp value.</summary>
    public const string HydraulicRamp = "hydraulic_ramp";

    /// <summary>The cold storage value.</summary>
    public const string ColdStorage = "cold_storage";

    /// <summary>The within grace period value.</summary>
    public const string WithinGracePeriod = "within_grace_period";

    /// <summary>The carrier late arrival excluded value.</summary>
    public const string CarrierLateArrivalExcluded = "carrier_late_arrival_excluded";

    /// <summary>The facility delay demurrage risk value.</summary>
    public const string FacilityDelayDemurrageRisk = "facility_delay_demurrage_risk";

    /// <summary>The force majeure value.</summary>
    public const string ForceMajeure = "force_majeure";

    /// <summary>Gets the all.</summary>
    public static IReadOnlyList<string> All { get; } = [PendingCarrier, Confirmed, CheckedIn, InYardQueue, CalledToDock, LoadingUnloading, Completed, NoShow, Cancelled];

    /// <summary>Gets the slot holding.</summary>
    public static IReadOnlyList<string> SlotHolding { get; } = [Confirmed, CheckedIn, InYardQueue, CalledToDock, LoadingUnloading];

    /// <summary>Gets the editable.</summary>
    public static IReadOnlyList<string> Editable { get; } = [PendingCarrier, Confirmed];

    /// <summary>Gets the dock types.</summary>
    public static IReadOnlyList<string> DockTypes { get; } = [HydraulicRamp, "van_bay", ColdStorage, "side_forklift"];

    /// <summary>Gets the equipment.</summary>
    public static IReadOnlyList<string> Equipment { get; } = ["forklift", "pallet_jack", "dock_leveler", "cold_seal"];

    /// <summary>Gets the directions.</summary>
    public static IReadOnlyList<string> Directions { get; } = ["inbound", "outbound"];

    /// <summary>Gets the reference types.</summary>
    public static IReadOnlyList<string> ReferenceTypes { get; } = [PurchaseOrder, "shipment", "ddt", Manual];

    /// <summary>Gets the languages.</summary>
    public static IReadOnlyList<string> Languages { get; } = ["it", "de", "fr", "en", "pl", "ro"];

    /// <summary>Gets the liabilities.</summary>
    public static IReadOnlyList<string> Liabilities { get; } = [WithinGracePeriod, CarrierLateArrivalExcluded, FacilityDelayDemurrageRisk, ForceMajeure];

    /// <summary>Gets the milestones.</summary>
    public static IReadOnlyList<string> Milestones { get; } = ["ARRIVED_AT_GATE", "CALLED_TO_DOCK", "OPERATIONS_STARTED", "OPERATIONS_COMPLETED", "EXITED_GATE"];

    /// <summary>Gets the channels.</summary>
    public static IReadOnlyList<string> Channels { get; } = ["sms", "whatsapp", "display"];
}
