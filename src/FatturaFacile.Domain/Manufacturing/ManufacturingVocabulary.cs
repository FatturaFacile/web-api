// <copyright file="ManufacturingVocabulary.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Domain.Manufacturing;

/// <summary>The closed value sets of the manufacturing master data.</summary>
public static class ManufacturingVocabulary
{
    /// <summary>The raw material item type.</summary>
    public const string RawMaterial = "raw_material";

    /// <summary>The phantom item and bill type.</summary>
    public const string Phantom = "phantom";

    /// <summary>The make procurement type.</summary>
    public const string Make = "make";

    /// <summary>The buy procurement type.</summary>
    public const string Buy = "buy";

    /// <summary>The default origin status.</summary>
    public const string NonOriginating = "non_originating";

    /// <summary>The draft revision status.</summary>
    public const string Draft = "draft";

    /// <summary>The revision status while an engineering change is open.</summary>
    public const string PendingEcoApproval = "pending_eco_approval";

    /// <summary>The released revision status.</summary>
    public const string Active = "active";

    /// <summary>The status of a revision replaced by a later one.</summary>
    public const string Superseded = "superseded";

    /// <summary>The internal machining operation type.</summary>
    public const string InternalMachining = "internal_machining";

    /// <summary>The bought operation type.</summary>
    public const string ExternalSubcontracting = "external_subcontracting";

    /// <summary>Gets the item types.</summary>
    public static IReadOnlyList<string> ItemTypes { get; } = [RawMaterial, "subassembly", "finished_good", Phantom];

    /// <summary>Gets the procurement types.</summary>
    public static IReadOnlyList<string> ProcurementTypes { get; } = [Make, Buy, "subcontract"];

    /// <summary>Gets the origin statuses.</summary>
    public static IReadOnlyList<string> OriginStatuses { get; } = ["originating", NonOriginating];

    /// <summary>Gets the bill of materials types.</summary>
    public static IReadOnlyList<string> BomTypes { get; } = ["standard", Phantom, "engineering", "process_formula", "disassembly"];

    /// <summary>Gets the component issue methods.</summary>
    public static IReadOnlyList<string> IssueMethods { get; } = ["manual", "backflush", "backflush_order_close"];

    /// <summary>Gets the work center statuses.</summary>
    public static IReadOnlyList<string> WorkCenterStatuses { get; } = [Active, "maintenance", "inactive", "decommissioned"];

    /// <summary>Gets the operation types.</summary>
    public static IReadOnlyList<string> OperationTypes { get; } = [InternalMachining, "manual_assembly", ExternalSubcontracting];

    /// <summary>Gets the routing statuses.</summary>
    public static IReadOnlyList<string> RoutingStatuses { get; } = [Draft, Active, "obsolete"];
}
