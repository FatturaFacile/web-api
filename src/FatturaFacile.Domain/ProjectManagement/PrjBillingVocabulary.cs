// <copyright file="PrjBillingVocabulary.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Domain.ProjectManagement;

/// <summary>The values of the project billing engine: billing models, contract life cycle, SAL certificates and guarantee retention.</summary>
public static class PrjBillingVocabulary
{
    /// <summary>Hours and costs are recharged to the customer.</summary>
    public const string TimeAndMaterials = "time_and_materials";

    /// <summary>A fixed price invoiced by milestones.</summary>
    public const string FixedMilestone = "fixed_milestone";

    /// <summary>Hours covered by a prepaid bank.</summary>
    public const string PrepaidRetainer = "prepaid_retainer";

    /// <summary>A fixed price invoiced by progress certificates (SAL).</summary>
    public const string SalProgress = "sal_progress";

    /// <summary>Every kind of billing at once.</summary>
    public const string Hybrid = "hybrid";

    /// <summary>The contract is being set up.</summary>
    public const string ContractDraft = "draft";

    /// <summary>The contract can be billed.</summary>
    public const string ContractActive = "active";

    /// <summary>The contract is paused.</summary>
    public const string ContractOnHold = "on_hold";

    /// <summary>The whole contract was billed.</summary>
    public const string ContractCompleted = "completed";

    /// <summary>The contract is closed and frozen.</summary>
    public const string ContractClosed = "closed";

    /// <summary>A certificate being drafted.</summary>
    public const string SalDraft = "draft";

    /// <summary>A certificate sent to the customer for approval.</summary>
    public const string SalPendingApproval = "pending_approval";

    /// <summary>A certificate approved by the customer.</summary>
    public const string SalApproved = "approved";

    /// <summary>A certificate invoiced.</summary>
    public const string SalInvoiced = "invoiced";

    /// <summary>A certificate cancelled before it was invoiced.</summary>
    public const string SalCancelled = "cancelled";

    /// <summary>The manager decides when the retention is released.</summary>
    public const string ReleaseManual = "manual";

    /// <summary>The retention is released when the customer accepts the work.</summary>
    public const string ReleaseOnAcceptance = "on_acceptance";

    /// <summary>The retention is released when the warranty period ends.</summary>
    public const string ReleaseOnWarrantyExpiry = "on_warranty_expiry";

    /// <summary>The retention is released when a milestone is completed.</summary>
    public const string ReleaseOnMilestone = "on_milestone";

    /// <summary>Retention withheld by an invoice.</summary>
    public const string RetentionWithheld = "withheld";

    /// <summary>Retention released to the customer's payment.</summary>
    public const string RetentionReleased = "released";

    /// <summary>A billing event of a time and materials invoice.</summary>
    public const string EventTimeAndMaterials = "time_and_materials";

    /// <summary>A billing event of a milestone invoice.</summary>
    public const string EventMilestone = "milestone";

    /// <summary>A billing event of a SAL invoice.</summary>
    public const string EventSal = "sal";

    /// <summary>A billing event of a retention release.</summary>
    public const string EventRetentionRelease = "retention_release";

    /// <summary>A billing event that produced an invoice.</summary>
    public const string EventInvoiced = "invoiced";

    /// <summary>A billing event settled without an invoice.</summary>
    public const string EventSettled = "settled";

    /// <summary>A retainer movement that adds prepaid hours or amount.</summary>
    public const string RetainerTopUp = "top_up";

    /// <summary>A retainer movement that burns approved hours.</summary>
    public const string RetainerConsumption = "consumption";

    /// <summary>The source of a consumption: a time entry.</summary>
    public const string RetainerSourceTimesheet = "timesheet";

    /// <summary>Work in progress valued at cost to cost.</summary>
    public const string WipCostToCost = "cost_to_cost_percentage_of_completion";

    /// <summary>Work in progress valued when the contract is completed.</summary>
    public const string WipCompletedContract = "completed_contract";

    /// <summary>Work in progress valued by the milestones completed.</summary>
    public const string WipMilestoneProgress = "milestone_progress";

    /// <summary>A valuation run that was booked.</summary>
    public const string WipPosted = "posted";

    /// <summary>The Italian jurisdiction.</summary>
    public const string JurisdictionItaly = "IT";

    /// <summary>The Swiss jurisdiction.</summary>
    public const string JurisdictionSwitzerland = "CH";

    /// <summary>Gets the billing models.</summary>
    public static IReadOnlyList<string> Models { get; } = [TimeAndMaterials, FixedMilestone, PrepaidRetainer, SalProgress, Hybrid];

    /// <summary>Gets the work in progress valuation methods.</summary>
    public static IReadOnlyList<string> WipMethods { get; } = [WipCostToCost, WipCompletedContract, WipMilestoneProgress];

    /// <summary>Gets the statuses of a billing contract.</summary>
    public static IReadOnlyList<string> ContractStatuses { get; } = [ContractDraft, ContractActive, ContractOnHold, ContractCompleted, ContractClosed];

    /// <summary>Gets the retention release rules.</summary>
    public static IReadOnlyList<string> ReleaseRules { get; } = [ReleaseManual, ReleaseOnAcceptance, ReleaseOnWarrantyExpiry, ReleaseOnMilestone];

    /// <summary>Gets the fiscal jurisdictions.</summary>
    public static IReadOnlyList<string> Jurisdictions { get; } = [JurisdictionItaly, JurisdictionSwitzerland];

    /// <summary>Gets the statuses of a certificate that is still open.</summary>
    public static IReadOnlyList<string> OpenSalStatuses { get; } = [SalDraft, SalPendingApproval, SalApproved];

    /// <summary>Tells whether the model bills hours and costs.</summary>
    /// <param name="model">The billing model.</param>
    /// <returns>Whether time and materials can be billed.</returns>
    public static bool BillsTimeAndMaterials(string model) => Is(model, TimeAndMaterials, PrepaidRetainer, Hybrid);

    /// <summary>Tells whether the model draws on the prepaid retainer.</summary>
    /// <param name="model">The billing model.</param>
    /// <returns>Whether hours are burned against the retainer.</returns>
    public static bool UsesRetainer(string model) => Is(model, PrepaidRetainer, Hybrid);

    /// <summary>Tells whether the model bills milestones.</summary>
    /// <param name="model">The billing model.</param>
    /// <returns>Whether milestones can be billed.</returns>
    public static bool BillsMilestones(string model) => Is(model, FixedMilestone, Hybrid);

    /// <summary>Tells whether the model bills by progress.</summary>
    /// <param name="model">The billing model.</param>
    /// <returns>Whether SAL certificates can be drafted.</returns>
    public static bool BillsProgress(string model) => Is(model, SalProgress, Hybrid);

    /// <summary>Gets the statuses a contract can move to from a status.</summary>
    /// <param name="status">The current status.</param>
    /// <returns>The reachable statuses.</returns>
    public static IReadOnlyList<string> NextStatuses(string status) => status switch
    {
        ContractDraft => [ContractActive, ContractClosed],
        ContractActive => [ContractOnHold, ContractCompleted, ContractClosed],
        ContractOnHold => [ContractActive, ContractClosed],
        ContractCompleted => [ContractClosed, ContractActive],
        _ => [],
    };

    private static bool Is(string model, params string[] accepted) => Array.Exists(accepted, a => string.Equals(a, model, StringComparison.Ordinal));
}
