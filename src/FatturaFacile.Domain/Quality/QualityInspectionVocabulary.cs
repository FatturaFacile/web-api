// <copyright file="QualityInspectionVocabulary.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Domain.Quality;

/// <summary>The fixed values of the quality inspection records.</summary>
public static class QualityInspectionVocabulary
{
    /// <summary>Inspection of goods received.</summary>
    public const string InboundGoodsReceipt = "inbound_goods_receipt";

    /// <summary>Inspection during a routing operation.</summary>
    public const string InProcess = "in_process_routing_operation";

    /// <summary>Inspection of the finished production output.</summary>
    public const string FinalOutput = "final_production_output";

    /// <summary>Inspection before shipping.</summary>
    public const string PreShipment = "pre_shipment";

    /// <summary>Every unit is checked.</summary>
    public const string EveryUnit = "every_unit";

    /// <summary>One unit every N is checked.</summary>
    public const string PeriodicEveryN = "periodic_every_n";

    /// <summary>ISO 2859-1 single sampling.</summary>
    public const string Aql = "iso2859_aql";

    /// <summary>Visual pass or fail check.</summary>
    public const string PassFail = "pass_fail_visual";

    /// <summary>Measured value against tolerance limits.</summary>
    public const string Quantitative = "quantitative_measurement";

    /// <summary>Check proven by a photo.</summary>
    public const string PhotoCheck = "photo_evidence";

    /// <summary>Check proven by a document.</summary>
    public const string DocumentCheck = "document_upload";

    /// <summary>Inspection or result not started.</summary>
    public const string Pending = "pending";

    /// <summary>Inspection with measurements, not closed.</summary>
    public const string InProgress = "in_progress";

    /// <summary>Inspection evaluated.</summary>
    public const string Completed = "completed";

    /// <summary>Inspection cancelled.</summary>
    public const string Cancelled = "cancelled";

    /// <summary>Passed result.</summary>
    public const string Pass = "pass";

    /// <summary>Failed result.</summary>
    public const string Fail = "fail";

    /// <summary>Failed result let through by a concession.</summary>
    public const string ConditionalPass = "conditional_pass";

    /// <summary>Gets the stages that open an inspection.</summary>
    public static IReadOnlyList<string> TriggerStages { get; } = [InboundGoodsReceipt, InProcess, FinalOutput, PreShipment];

    /// <summary>Gets the stages at which the lot is held until the inspection passes.</summary>
    public static IReadOnlyList<string> HoldStages { get; } = [InboundGoodsReceipt, FinalOutput];

    /// <summary>Gets the sampling methods.</summary>
    public static IReadOnlyList<string> SamplingMethods { get; } = [EveryUnit, PeriodicEveryN, Aql];

    /// <summary>Gets the check types.</summary>
    public static IReadOnlyList<string> CheckTypes { get; } = [PassFail, Quantitative, PhotoCheck, DocumentCheck];

    /// <summary>Gets the general inspection levels.</summary>
    public static IReadOnlyList<string> InspectionLevels { get; } = ["I", "II", "III"];

    /// <summary>Gets the inspection statuses.</summary>
    public static IReadOnlyList<string> Statuses { get; } = [Pending, InProgress, Completed, Cancelled];

    /// <summary>Gets the inspection results.</summary>
    public static IReadOnlyList<string> Results { get; } = [Pending, Pass, Fail, ConditionalPass];

    /// <summary>Gets the non-conformity report sources of the inspection module.</summary>
    public static IReadOnlyList<string> NcrSources { get; } = ["supplier_defect", "internal_production", "customer_complaint"];

    /// <summary>Gets the non-conformity report severities.</summary>
    public static IReadOnlyList<string> NcrSeverities { get; } = [QualityVocabulary.Minor, QualityVocabulary.Major, QualityVocabulary.Critical];

    /// <summary>Gets the non-conformity report dispositions.</summary>
    public static IReadOnlyList<string> NcrDispositions { get; } = [Pending, "rework", "scrap", "return_to_supplier", "use_as_is"];

    /// <summary>Gets the non-conformity report statuses.</summary>
    public static IReadOnlyList<string> NcrStatuses { get; } = ["open", "disposition_executed", "closed"];

    /// <summary>Gets the 8D statuses.</summary>
    public static IReadOnlyList<string> EightDStatuses { get; } = ["draft", InProgress, "verification", "closed"];

    /// <summary>Gets the 8D disciplines.</summary>
    public static IReadOnlyList<string> EightDDisciplines { get; } = ["d1_team", "d2_problem", "d3_containment", "d4_root_cause", "d5_corrective_actions", "d6_implementation", "d7_prevention", "d8_recognition"];

    /// <summary>Gets the 8D action kinds.</summary>
    public static IReadOnlyList<string> ActionKinds { get; } = ["containment", "corrective", "preventive"];

    /// <summary>Gets the 8D action statuses.</summary>
    public static IReadOnlyList<string> ActionStatuses { get; } = ["open", "done", "verified"];

    /// <summary>Gets the Ishikawa categories.</summary>
    public static IReadOnlyList<string> FishboneCategories { get; } = ["man", "machine", "method", "material", "measurement", "environment"];

    /// <summary>Gets the 8D verification outcomes.</summary>
    public static IReadOnlyList<string> VerificationOutcomes { get; } = ["effective", "not_effective"];

    /// <summary>Gets the EN 10204 certificate types.</summary>
    public static IReadOnlyList<string> CertificateTypes { get; } = ["2.1", "3.1"];
}
