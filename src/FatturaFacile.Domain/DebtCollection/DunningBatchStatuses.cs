// <copyright file="DunningBatchStatuses.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Domain.DebtCollection;

/// <summary>The statuses of a dispatch batch.</summary>
public static class DunningBatchStatuses
{
    /// <summary>Created, nothing tried yet.</summary>
    public const string Pending = "pending";

    /// <summary>Some notices are still waiting.</summary>
    public const string Processing = "processing";

    /// <summary>Every notice was sent.</summary>
    public const string Completed = "completed";

    /// <summary>Some notices were sent and some failed.</summary>
    public const string Partial = "partial";

    /// <summary>Every notice failed.</summary>
    public const string Failed = "failed";
}
