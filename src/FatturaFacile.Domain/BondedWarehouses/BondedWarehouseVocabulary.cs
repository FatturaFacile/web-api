// <copyright file="BondedWarehouseVocabulary.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Domain.BondedWarehouses;

/// <summary>
/// The codes of the bonded warehouse module, stored as strings and listed by the reference endpoint.
/// </summary>
public static class BondedWarehouseVocabulary
{
    /// <summary>Private customs warehouse of the Union Customs Code (7100).</summary>
    public const string CduPrivate7100 = "CDU_Private_7100";

    /// <summary>Swiss open bonded warehouse (OZL).</summary>
    public const string SwissOzl = "Swiss_OZL";

    /// <summary>Swiss free warehouse.</summary>
    public const string SwissZollfreilager = "Swiss_Zollfreilager_ZE";

    /// <summary>Italian IVA warehouse (art. 50-bis DL 331/93).</summary>
    public const string VatDepot = "VatDepot_Art50Bis";

    /// <summary>No AEO certification.</summary>
    public const string AeoNone = "None";

    /// <summary>Union import declaration to a warehouse.</summary>
    public const string Im7 = "IM7";

    /// <summary>Swiss Passar import declaration.</summary>
    public const string PassarImport = "Passar_Import";

    /// <summary>External transit declaration.</summary>
    public const string T1 = "T1";

    /// <summary>Lot under customs supervision, nothing discharged.</summary>
    public const string StatusSuspended = "NonUnion_Suspended";

    /// <summary>Lot under a usual handling operation.</summary>
    public const string StatusUsualHandling = "UsualHandling_InProgress";

    /// <summary>Lot partly discharged.</summary>
    public const string StatusPartiallyDischarged = "PartiallyDischarged";

    /// <summary>Lot with no quantity left.</summary>
    public const string StatusFullyDischarged = "FullyDischarged";

    /// <summary>Release for free circulation: duties and VAT become due.</summary>
    public const string Im4FreeCirculation = "IM4_FreeCirculation";

    /// <summary>Usual handling (Annex 71-03): no customs debt, the MRN lineage is kept.</summary>
    public const string UsualHandling = "UsualHandling_Annex71_03";

    /// <summary>Oldest lots first.</summary>
    public const string Fifo = "FIFO";

    /// <summary>The lots named by the operator.</summary>
    public const string SpecificMrn = "Specific_MRN";

    /// <summary>Guarantee ledger reference of an inbound MRN.</summary>
    public const string ReferenceMrnInbound = "MRN_Inbound";

    /// <summary>Guarantee ledger reference of a discharge.</summary>
    public const string ReferenceMrnDischarge = "MRN_Discharge";

    /// <summary>Guarantee engaged.</summary>
    public const string Engage = "Engage";

    /// <summary>Guarantee released.</summary>
    public const string Release = "Release";

    /// <summary>Audit without discrepancy.</summary>
    public const string DiscrepancyMatched = "Matched";

    /// <summary>Audit with a minor variance.</summary>
    public const string DiscrepancyMinor = "Minor_Variance";

    /// <summary>Audit with a critical variance.</summary>
    public const string DiscrepancyCritical = "Critical_Alert_ADM_UDSC";

    /// <summary>Proposal waiting for the warehouse keeper.</summary>
    public const string ProposalPending = "pending";

    /// <summary>Proposal registered as an MRN lot.</summary>
    public const string ProposalRegistered = "registered";

    /// <summary>Proposal rejected.</summary>
    public const string ProposalRejected = "rejected";

    /// <summary>Load of goods in free circulation.</summary>
    public const string InboundFreeCirculation = "Inbound_FreeCirculation";

    /// <summary>Load of goods from another EU State.</summary>
    public const string InboundIntraEu = "Inbound_IntraEU";

    /// <summary>Transfer from another IVA warehouse without VAT.</summary>
    public const string InternalTransfer = "Internal_Transfer_NoVAT";

    /// <summary>Extraction with TD22.</summary>
    public const string ExtractionTd22 = "Extraction_TD22";

    /// <summary>Extraction with TD23.</summary>
    public const string ExtractionTd23 = "Extraction_TD23";

    /// <summary>Extraction with a letter of intent.</summary>
    public const string ExtractionLetterOfIntent = "Extraction_LetterOfIntent";

    /// <summary>TD22 self-invoice.</summary>
    public const string SdiTd22 = "TD22";

    /// <summary>TD23 self-invoice.</summary>
    public const string SdiTd23 = "TD23";

    /// <summary>No self-invoice.</summary>
    public const string SdiNone = "None";

    /// <summary>WMS against customs book.</summary>
    public const string AuditPhysical = "Physical_Book_Reconciliation";

    /// <summary>Security check of a partner.</summary>
    public const string AuditPartner = "Security_Partner_Check";

    /// <summary>Usual handling verification.</summary>
    public const string AuditHandling = "Usual_Handling_Verification";

    /// <summary>Guarantee threshold check.</summary>
    public const string AuditCgu = "CGU_Threshold_Check";

    /// <summary>Regimes of an authorization.</summary>
    public static readonly IReadOnlyList<string> RegimeTypes = [CduPrivate7100, SwissOzl, SwissZollfreilager, VatDepot];

    /// <summary>Warehouse subtypes.</summary>
    public static readonly IReadOnlyList<string> WarehouseSubtypes = ["Type_C", "Type_D", "Type_E", "Private"];

    /// <summary>AEO certifications.</summary>
    public static readonly IReadOnlyList<string> AeoStatuses = [AeoNone, "AEOC", "AEOS", "AEOF"];

    /// <summary>Inbound declaration types.</summary>
    public static readonly IReadOnlyList<string> DeclarationTypes = [Im7, PassarImport, T1];

    /// <summary>Lot statuses.</summary>
    public static readonly IReadOnlyList<string> CustomsStatuses = [StatusSuspended, StatusUsualHandling, StatusPartiallyDischarged, StatusFullyDischarged];

    /// <summary>Discharge types.</summary>
    public static readonly IReadOnlyList<string> DischargeTypes = [Im4FreeCirculation, "EX3_ReExport", "Passar_Export", "T1_Transit", UsualHandling];

    /// <summary>Allocation methods.</summary>
    public static readonly IReadOnlyList<string> AllocationMethods = [Fifo, SpecificMrn];

    /// <summary>Usual handling operations.</summary>
    public static readonly IReadOnlyList<string> UsualHandlingOperations = ["Repacking", "Labeling", "Kitting", "Sorting", "Cleaning", "Testing", "Marking"];

    /// <summary>Guarantee ledger reference types.</summary>
    public static readonly IReadOnlyList<string> CguReferenceTypes = [ReferenceMrnInbound, ReferenceMrnDischarge, "Manual_Adjustment"];

    /// <summary>Guarantee ledger directions.</summary>
    public static readonly IReadOnlyList<string> CguDirections = [Engage, Release];

    /// <summary>IVA warehouse movement types.</summary>
    public static readonly IReadOnlyList<string> VatMovementTypes =
        [InboundFreeCirculation, InboundIntraEu, InternalTransfer, ExtractionTd22, ExtractionTd23, ExtractionLetterOfIntent];

    /// <summary>SdI document types of an extraction.</summary>
    public static readonly IReadOnlyList<string> SdiDocumentTypes = [SdiTd22, SdiTd23, SdiNone];

    /// <summary>AEO audit types.</summary>
    public static readonly IReadOnlyList<string> AuditTypes = [AuditPhysical, AuditPartner, AuditHandling, AuditCgu];

    /// <summary>AEO discrepancy statuses.</summary>
    public static readonly IReadOnlyList<string> DiscrepancyStatuses = [DiscrepancyMatched, DiscrepancyMinor, DiscrepancyCritical];

    /// <summary>Guarantee currencies.</summary>
    public static readonly IReadOnlyList<string> Currencies = ["EUR", "CHF"];
}
