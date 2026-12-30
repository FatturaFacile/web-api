// <copyright file="WorkflowRoutes.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Api.Workflows;

/// <summary>The route and modules of the workflow endpoints.</summary>
public static class WorkflowRoutes
{
    /// <summary>The route of the definitions.</summary>
    public const string Root = "api/v{version:apiVersion}/workflows";

    /// <summary>The route of the instances.</summary>
    public const string Instances = Root + "/instances";

    /// <summary>The route of the definitions.</summary>
    public const string Definitions = "api/v{version:apiVersion}/workflows/definitions";

    /// <summary>The route of the approval matrices.</summary>
    public const string Matrices = Root + "/matrices";

    /// <summary>The route of the delegations.</summary>
    public const string Delegations = Root + "/delegations";

    /// <summary>The route of the escalation rules.</summary>
    public const string EscalationRules = Root + "/escalation-rules";

    /// <summary>The route of the business calendars.</summary>
    public const string Calendars = Root + "/calendars";

    /// <summary>The route of the single-use approval links.</summary>
    public const string RemoteApproval = Root + "/remote-approval";

    /// <summary>The route of the SLA report.</summary>
    public const string SlaReport = Root + "/sla-report";

    /// <summary>The module everybody reads with.</summary>
    public const string Module = "workflow";

    /// <summary>The module that designs the workflows: owners and administrators write.</summary>
    public const string DesignModule = "workflow_design";

    /// <summary>The prefix of the translated messages.</summary>
    public const string Messages = "workflowApi.message.";
}
