// <copyright file="RtiVocabulary.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Domain.ReturnableItems;

/// <summary>The codes stored by the returnable transport items (Laravel "ReturnableTransportItems" enums).</summary>
public static class RtiVocabulary
{
    /// <summary>The serialized.</summary>
    public const string Serialized = "serialized";

    /// <summary>The pool quantitative.</summary>
    public const string PoolQuantitative = "pool_quantitative";

    /// <summary>The customer.</summary>
    public const string Customer = "customer";

    /// <summary>The supplier.</summary>
    public const string Supplier = "supplier";

    /// <summary>The carrier.</summary>
    public const string Carrier = "carrier";

    /// <summary>The warehouse.</summary>
    public const string Warehouse = "warehouse";

    /// <summary>The outbound to customer.</summary>
    public const string OutboundToCustomer = "outbound_to_customer";

    /// <summary>The return from customer.</summary>
    public const string ReturnFromCustomer = "return_from_customer";

    /// <summary>The outbound to supplier.</summary>
    public const string OutboundToSupplier = "outbound_to_supplier";

    /// <summary>The return from supplier.</summary>
    public const string ReturnFromSupplier = "return_from_supplier";

    /// <summary>The internal transfer.</summary>
    public const string InternalTransfer = "internal_transfer";

    /// <summary>The pool adjustment.</summary>
    public const string PoolAdjustment = "pool_adjustment";

    /// <summary>The declared lost buyout.</summary>
    public const string DeclaredLostBuyout = "declared_lost_buyout";

    /// <summary>The available clean.</summary>
    public const string AvailableClean = "available_clean";

    /// <summary>The in use in house.</summary>
    public const string InUseInHouse = "in_use_in_house";

    /// <summary>The at customer.</summary>
    public const string AtCustomer = "at_customer";

    /// <summary>The at supplier.</summary>
    public const string AtSupplier = "at_supplier";

    /// <summary>The returned pending sanitation.</summary>
    public const string ReturnedPendingSanitation = "returned_pending_sanitation";

    /// <summary>The in sanitation.</summary>
    public const string InSanitation = "in_sanitation";

    /// <summary>The quarantined incompatible.</summary>
    public const string QuarantinedIncompatible = "quarantined_incompatible";

    /// <summary>The inspection expired.</summary>
    public const string InspectionExpired = "inspection_expired";

    /// <summary>The maintenance.</summary>
    public const string Maintenance = "maintenance";

    /// <summary>The lost billed.</summary>
    public const string LostBilled = "lost_billed";

    /// <summary>The scrapped.</summary>
    public const string Scrapped = "scrapped";

    /// <summary>The charge.</summary>
    public const string Charge = "charge";

    /// <summary>The refund.</summary>
    public const string Refund = "refund";

    /// <summary>The forfeit.</summary>
    public const string Forfeit = "forfeit";

    /// <summary>The pending.</summary>
    public const string Pending = "pending";

    /// <summary>The scheduled on route.</summary>
    public const string ScheduledOnRoute = "scheduled_on_route";

    /// <summary>The completed.</summary>
    public const string Completed = "completed";

    /// <summary>The cancelled.</summary>
    public const string Cancelled = "cancelled";

    /// <summary>The scheduled.</summary>
    public const string Scheduled = "scheduled";

    /// <summary>The in progress.</summary>
    public const string InProgress = "in_progress";

    /// <summary>The passed.</summary>
    public const string Passed = "passed";

    /// <summary>The failed quarantined.</summary>
    public const string FailedQuarantined = "failed_quarantined";

    /// <summary>The standard wash.</summary>
    public const string StandardWash = "standard_wash";

    /// <summary>The high temp sanitization.</summary>
    public const string HighTempSanitization = "high_temp_sanitization";

    /// <summary>The chemical neutralization.</summary>
    public const string ChemicalNeutralization = "chemical_neutralization";

    /// <summary>The allergen decontamination.</summary>
    public const string AllergenDecontamination = "allergen_decontamination";

    /// <summary>The adr inspection25 years.</summary>
    public const string AdrInspection25Years = "adr_periodic_inspection_2_5y";

    /// <summary>The adr inspection5 years.</summary>
    public const string AdrInspection5Years = "adr_periodic_inspection_5y";

    /// <summary>The draft.</summary>
    public const string Draft = "draft";

    /// <summary>The approved.</summary>
    public const string Approved = "approved";

    /// <summary>The invoiced.</summary>
    public const string Invoiced = "invoiced";

    /// <summary>The monthly demurrage rental.</summary>
    public const string MonthlyDemurrageRental = "monthly_demurrage_rental";

    /// <summary>The lost asset buyout.</summary>
    public const string LostAssetBuyout = "lost_asset_buyout";

    /// <summary>The monthly.</summary>
    public const string Monthly = "monthly";

    /// <summary>The on return.</summary>
    public const string OnReturn = "on_return";

    /// <summary>Gets the container categories.</summary>
    public static IReadOnlyList<string> Categories { get; } =
    [
        "ibc_tank", "cable_reel", "glass_rack", "klt_box", "gitterbox", "isothermal_box", "pallet_pool",
        "epal_eur1", "epal_eur2", "epal_eur3", "epal_eur6", "stillage", "speed_box", "other",
    ];

    /// <summary>Gets the counterparty kinds.</summary>
    public static IReadOnlyList<string> CounterpartyTypes { get; } = [Customer, Supplier, Carrier];

    /// <summary>Gets the sanitation cycle types.</summary>
    public static IReadOnlyList<string> CycleTypes { get; } =
        [StandardWash, HighTempSanitization, ChemicalNeutralization, AllergenDecontamination, AdrInspection25Years, AdrInspection5Years];

    /// <summary>Gets the movement types that open a custody.</summary>
    public static IReadOnlyList<string> OpeningMovements { get; } = [OutboundToCustomer, OutboundToSupplier, PoolAdjustment];

    /// <summary>Whether a value is one of the codes, compared ordinally.</summary>
    /// <param name="value">Value to check.</param>
    /// <param name="codes">The codes.</param>
    /// <returns>True when the value is one of the codes.</returns>
    public static bool Among(string? value, params string[] codes) => codes.Contains(value, StringComparer.Ordinal);

    /// <summary>Whether the unit is with a counterparty.</summary>
    /// <param name="status">Status of the record.</param>
    /// <returns>True when the unit is at a customer or at a supplier.</returns>
    public static bool IsOutside(string status) => Among(status, AtCustomer, AtSupplier);

    /// <summary>Whether the status forbids a dispatch.</summary>
    /// <param name="status">Status of the record.</param>
    /// <returns>True when a unit in this status cannot be dispatched.</returns>
    public static bool BlocksDispatch(string status) =>
        Among(status, ReturnedPendingSanitation, InSanitation, QuarantinedIncompatible, InspectionExpired, Maintenance, LostBilled, Scrapped);

    /// <summary>Whether the cycle is an ADR periodic inspection.</summary>
    /// <param name="cycleType">The cycle type.</param>
    /// <returns>True when the cycle type is a periodic ADR inspection.</returns>
    public static bool IsInspection(string cycleType) => Among(cycleType, AdrInspection25Years, AdrInspection5Years);

}
