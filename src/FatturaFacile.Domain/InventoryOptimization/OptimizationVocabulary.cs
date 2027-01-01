// <copyright file="OptimizationVocabulary.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Domain.InventoryOptimization;

/// <summary>The optimization vocabulary.</summary>
public static class OptimizationVocabulary
{
    /// <summary>The revenue.</summary>
    public const string Revenue = "revenue";

    /// <summary>The contribution margin.</summary>
    public const string ContributionMargin = "contribution_margin";

    /// <summary>The pick frequency.</summary>
    public const string PickFrequency = "pick_frequency";

    /// <summary>The action ok.</summary>
    public const string ActionOk = "OK";

    /// <summary>The action internal transfer.</summary>
    public const string ActionInternalTransfer = "INTERNAL_TRANSFER";

    /// <summary>The action external po.</summary>
    public const string ActionExternalPo = "EXTERNAL_PO";

    /// <summary>The transfer pending.</summary>
    public const string TransferPending = "PENDING";

    /// <summary>The transfer approved.</summary>
    public const string TransferApproved = "APPROVED";

    /// <summary>The transfer rejected.</summary>
    public const string TransferRejected = "REJECTED";

    /// <summary>The transfer executed.</summary>
    public const string TransferExecuted = "EXECUTED";

    /// <summary>The by quantity.</summary>
    public const string ByQuantity = "quantity";

    /// <summary>The by value.</summary>
    public const string ByValue = "value";

    /// <summary>The by fixed share.</summary>
    public const string ByFixedShare = "fixed_share";

    /// <summary>The consortium active.</summary>
    public const string ConsortiumActive = "ACTIVE";

    /// <summary>The consortium closed.</summary>
    public const string ConsortiumClosed = "CLOSED";

    /// <summary>The member invited.</summary>
    public const string MemberInvited = "INVITED";

    /// <summary>The member accepted.</summary>
    public const string MemberAccepted = "ACCEPTED";

    /// <summary>The member declined.</summary>
    public const string MemberDeclined = "DECLINED";

    /// <summary>The member withdrawn.</summary>
    public const string MemberWithdrawn = "WITHDRAWN";

    /// <summary>The run draft.</summary>
    public const string RunDraft = "DRAFT";

    /// <summary>The run approved.</summary>
    public const string RunApproved = "APPROVED";

    /// <summary>The run ordered.</summary>
    public const string RunOrdered = "ORDERED";

    /// <summary>The run cancelled.</summary>
    public const string RunCancelled = "CANCELLED";

    /// <summary>The accept.</summary>
    public const string Accept = "accept";

    /// <summary>The decline.</summary>
    public const string Decline = "decline";

    /// <summary>The withdraw.</summary>
    public const string Withdraw = "withdraw";

    /// <summary>The abc criteria.</summary>
    public static readonly IReadOnlyList<string> AbcCriteria = [Revenue, ContributionMargin, PickFrequency];

    /// <summary>The quadrants.</summary>
    public static readonly IReadOnlyList<string> Quadrants = ["AX", "AY", "AZ", "BX", "BY", "BZ", "CX", "CY", "CZ"];

    /// <summary>The suggested actions.</summary>
    public static readonly IReadOnlyList<string> SuggestedActions = [ActionOk, ActionInternalTransfer, ActionExternalPo];

    /// <summary>The transfer statuses.</summary>
    public static readonly IReadOnlyList<string> TransferStatuses = [TransferPending, TransferApproved, TransferRejected, TransferExecuted];

    /// <summary>The allocation methods.</summary>
    public static readonly IReadOnlyList<string> AllocationMethods = [ByQuantity, ByValue, ByFixedShare];

    /// <summary>The default service level percentage of each quadrant.</summary>
    public static readonly IReadOnlyDictionary<string, double> DefaultServiceLevels = new Dictionary<string, double>(StringComparer.Ordinal)
    {
        ["AX"] = 99,
        ["AY"] = 98,
        ["AZ"] = 95,
        ["BX"] = 97,
        ["BY"] = 95,
        ["BZ"] = 92,
        ["CX"] = 92,
        ["CY"] = 90,
        ["CZ"] = 85,
    };
}
