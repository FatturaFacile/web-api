// <copyright file="WorkflowAuditEvents.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Workflows.Engine;

/// <summary>The events of the audit chain.</summary>
public static class WorkflowAuditEvents
{
    /// <summary>The instance was started.</summary>
    public const string Started = "instance_started";

    /// <summary>A step was assigned.</summary>
    public const string Assigned = "step_assigned";

    /// <summary>A decision was recorded.</summary>
    public const string Decided = "decision_recorded";

    /// <summary>A step was handed over.</summary>
    public const string Reassigned = "step_reassigned";

    /// <summary>The instance was approved.</summary>
    public const string Approved = "instance_approved";

    /// <summary>The instance was rejected.</summary>
    public const string Rejected = "instance_rejected";

    /// <summary>The instance was cancelled.</summary>
    public const string Cancelled = "instance_cancelled";

    /// <summary>The instance was withdrawn.</summary>
    public const string Withdrawn = "instance_withdrawn";

    /// <summary>A step was not decided in time.</summary>
    public const string TimedOut = "step_timed_out";

    /// <summary>The assignee of a step was reminded.</summary>
    public const string Reminded = "step_reminder_sent";

    /// <summary>A step was escalated.</summary>
    public const string Escalated = "step_escalated";

    /// <summary>The instance expired because nobody decided in time.</summary>
    public const string Expired = "instance_expired";

    /// <summary>The engine could not go on.</summary>
    public const string Blocked = "instance_blocked";
}
