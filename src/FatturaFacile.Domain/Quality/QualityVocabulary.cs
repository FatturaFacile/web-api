// <copyright file="QualityVocabulary.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Domain.Quality;

/// <summary>The coded values of the quality module.</summary>
public static class QualityVocabulary
{
    /// <summary>A procedure waiting for a decision.</summary>
    public const string PendingApproval = "pending_approval";

    /// <summary>An effective procedure.</summary>
    public const string Approved = "approved";

    /// <summary>A withdrawn procedure.</summary>
    public const string Obsolete = "obsolete";

    /// <summary>The "open" value.</summary>
    public const string Open = "open";

    /// <summary>The "investigating" value.</summary>
    public const string Investigating = "investigating";

    /// <summary>The "containment" value.</summary>
    public const string Containment = "containment";

    /// <summary>The "rca_in_progress" value.</summary>
    public const string RcaInProgress = "rca_in_progress";

    /// <summary>The "capa_in_progress" value.</summary>
    public const string CapaInProgress = "capa_in_progress";

    /// <summary>The "verification" value.</summary>
    public const string Verification = "verification";

    /// <summary>The "closed" value.</summary>
    public const string Closed = "closed";

    /// <summary>The "cancelled" value.</summary>
    public const string Cancelled = "cancelled";

    /// <summary>The "in_progress" value.</summary>
    public const string InProgress = "in_progress";

    /// <summary>The "verified" value.</summary>
    public const string Verified = "verified";

    /// <summary>The "minor" value.</summary>
    public const string Minor = "minor";

    /// <summary>The "major" value.</summary>
    public const string Major = "major";

    /// <summary>The "critical" value.</summary>
    public const string Critical = "critical";

    /// <summary>The "medium" value.</summary>
    public const string Medium = "medium";

    /// <summary>The "corrective" value.</summary>
    public const string Corrective = "corrective";

    /// <summary>The "manufacturing" value.</summary>
    public const string Manufacturing = "manufacturing";

    /// <summary>A preventive action.</summary>
    public const string Preventive = "preventive";

    /// <summary>A carried out action waiting for its effectiveness check.</summary>
    public const string Completed = "completed";

    /// <summary>An action whose check found it not effective.</summary>
    public const string Ineffective = "ineffective";

    /// <summary>The effective result of a check.</summary>
    public const string Effective = "effective";

    /// <summary>The not effective result of a check.</summary>
    public const string NotEffective = "not_effective";

    /// <summary>An analysis being written.</summary>
    public const string Draft = "draft";

    /// <summary>A concluded analysis.</summary>
    public const string Concluded = "concluded";

    /// <summary>The 5 Whys method.</summary>
    public const string FiveWhys = "five_whys";

    /// <summary>The Ishikawa (6M) method.</summary>
    public const string Ishikawa = "ishikawa";

    /// <summary>The 8D report method.</summary>
    public const string EightD = "eight_d";

    /// <summary>The status of a planned audit.</summary>
    public const string Planned = "planned";

    /// <summary>The result of a checklist item not yet assessed.</summary>
    public const string Pending = "pending";

    /// <summary>The result of a conforming checklist item.</summary>
    public const string Conforming = "conforming";

    /// <summary>The result of a non-conforming checklist item.</summary>
    public const string Nonconforming = "nonconforming";

    /// <summary>The result of a checklist item that does not apply.</summary>
    public const string NotApplicable = "not_applicable";

    /// <summary>The observation classification and result.</summary>
    public const string Observation = "observation";

    /// <summary>The opportunity for improvement classification.</summary>
    public const string Opportunity = "opportunity";

    /// <summary>The major non-conformity classification.</summary>
    public const string MajorNc = "major_nc";

    /// <summary>The minor non-conformity classification.</summary>
    public const string MinorNc = "minor_nc";

    /// <summary>The internal audit type.</summary>
    public const string InternalAudit = "internal";

    /// <summary>The source of a non-conformity raised by an audit finding.</summary>
    public const string AuditSource = "audit";

    /// <summary>The kind of an image evidence.</summary>
    public const string Photo = "photo";

    /// <summary>The kind of a document evidence.</summary>
    public const string Document = "document";

    /// <summary>A complaint that has just been registered.</summary>
    public const string Received = "received";

    /// <summary>A complaint answered to the customer.</summary>
    public const string Replied = "replied";

    /// <summary>A complaint refused as not justified.</summary>
    public const string Rejected = "rejected";

    /// <summary>The default complaint channel.</summary>
    public const string EmailChannel = "email";

    /// <summary>The non-conformity source of complaints.</summary>
    public const string CustomerComplaint = "customer_complaint";

    /// <summary>An instrument or characteristic in use.</summary>
    public const string ActiveStatus = "active";

    /// <summary>An instrument whose latest calibration was out of tolerance.</summary>
    public const string QuarantinedStatus = "quarantined";

    /// <summary>An instrument taken out of service.</summary>
    public const string RetiredStatus = "retired";

    /// <summary>A passed calibration.</summary>
    public const string Pass = "pass";

    /// <summary>A calibration that found the instrument out of tolerance.</summary>
    public const string OutOfTolerance = "out_of_tolerance";

    /// <summary>The guard band decision rule.</summary>
    public const string GuardBand = "guard_band";

    /// <summary>Gets the calibration results.</summary>
    public static IReadOnlyList<string> CalibrationResults { get; } = [Pass, "adjusted", OutOfTolerance];

    /// <summary>Gets the conformity decision rules.</summary>
    public static IReadOnlyList<string> DecisionRules { get; } = ["simple_acceptance", GuardBand];

    /// <summary>Gets the statuses of an SPC characteristic.</summary>
    public static IReadOnlyList<string> CharacteristicStatuses { get; } = [ActiveStatus, "archived"];

    /// <summary>Gets the complaint channels.</summary>
    public static IReadOnlyList<string> ComplaintChannels { get; } = [EmailChannel, "phone", "letter", "web", "in_person", "other"];

    /// <summary>Gets the states of a complaint that can still change.</summary>
    public static IReadOnlyList<string> OpenComplaintStatuses { get; } = [Received, Investigating, Replied];

    /// <summary>Gets the audit types.</summary>
    public static IReadOnlyList<string> AuditTypes { get; } = [InternalAudit, "process", "supplier"];

    /// <summary>Gets the checklist results.</summary>
    public static IReadOnlyList<string> ChecklistResults { get; } = [Pending, Conforming, Nonconforming, Observation, NotApplicable];

    /// <summary>Gets the finding classifications.</summary>
    public static IReadOnlyList<string> FindingClassifications { get; } = [MajorNc, MinorNc, Observation, Opportunity];

    /// <summary>Gets the action types.</summary>
    public static IReadOnlyList<string> ActionTypes { get; } = [Corrective, Preventive];

    /// <summary>Gets the results of an effectiveness check.</summary>
    public static IReadOnlyList<string> EffectivenessResults { get; } = [Effective, NotEffective];

    /// <summary>Gets the root cause analysis methods.</summary>
    public static IReadOnlyList<string> RcaMethods { get; } = [FiveWhys, Ishikawa, EightD];

    /// <summary>Gets the Ishikawa categories.</summary>
    public static IReadOnlyList<string> IshikawaCategories { get; } = ["man", "machine", "method", "material", "measurement", "environment"];

    /// <summary>Gets the 5W2H keys of discipline D2.</summary>
    public static IReadOnlyList<string> FiveWTwoH { get; } = ["who", "what", "where", "when", "why", "how", "how_many"];

    /// <summary>Gets the preventive measure types of discipline D7.</summary>
    public static IReadOnlyList<string> MeasureTypes { get; } = ["fmea", "control_plan", "sop", "training", "other"];

    /// <summary>Gets the sources.</summary>
    public static IReadOnlyList<string> Sources { get; } = ["supplier", CustomerComplaint, "internal", "audit", Manufacturing];

    /// <summary>Gets the severities.</summary>
    public static IReadOnlyList<string> Severities { get; } = [Minor, Major, Critical];

    /// <summary>Gets the priorities.</summary>
    public static IReadOnlyList<string> Priorities { get; } = ["low", Medium, "high", "urgent"];

    /// <summary>Gets the containment types.</summary>
    public static IReadOnlyList<string> ContainmentTypes { get; } = ["quarantine", "rework", "scrap", "sort", "return_to_vendor", "use_as_is"];

    /// <summary>Gets the statuses of a non-conformity that can still change.</summary>
    public static IReadOnlyList<string> OpenStatuses { get; } = [Open, Investigating, Containment, RcaInProgress, CapaInProgress, Verification];

    /// <summary>Gets the statuses of an action that is not implemented yet.</summary>
    public static IReadOnlyList<string> PendingActionStatuses { get; } = [Open, InProgress];

    /// <summary>Gets the statuses of an action that do not block the closure.</summary>
    public static IReadOnlyList<string> SettledActionStatuses { get; } = [Verified, Cancelled];

    /// <summary>Gets the statuses a manual move can reach.</summary>
    public static IReadOnlyList<string> TransitionTargets { get; } = [Investigating, Containment, RcaInProgress, CapaInProgress, Verification];

    /// <summary>Gets the manual workflow moves from a status; closing and cancelling have their own operations.</summary>
    /// <param name="from">The current status.</param>
    /// <returns>The reachable statuses.</returns>
    public static IReadOnlyList<string> TransitionsFrom(string from) => from switch
    {
        Open => [Investigating, Containment, RcaInProgress],
        Investigating => [Containment, RcaInProgress, CapaInProgress],
        Containment => [RcaInProgress, CapaInProgress],
        RcaInProgress => [Containment, CapaInProgress],
        CapaInProgress => [RcaInProgress, Verification],
        Verification => [CapaInProgress],
        _ => [],
    };
}
