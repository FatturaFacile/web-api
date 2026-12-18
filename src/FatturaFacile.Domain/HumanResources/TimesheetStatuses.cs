// <copyright file="TimesheetStatuses.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Domain.HumanResources;

/// <summary>The statuses of a timesheet.</summary>
public static class TimesheetStatuses
{
    /// <summary>The hours were submitted and wait for approval.</summary>
    public const string Submitted = "submitted";

    /// <summary>A workflow is deciding the timesheet.</summary>
    public const string PendingApproval = "pending_approval";

    /// <summary>The hours were approved.</summary>
    public const string Approved = "approved";
}
