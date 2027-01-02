// <copyright file="CrmStepLogStatuses.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Domain.Crm;

/// <summary>The outcomes of an executed step.</summary>
public static class CrmStepLogStatuses
{
    /// <summary>The "sent" value.</summary>
    public const string Sent = "sent";

    /// <summary>The "skipped" value.</summary>
    public const string Skipped = "skipped";

    /// <summary>The "executed" value.</summary>
    public const string Executed = "executed";

    /// <summary>The "waited" value.</summary>
    public const string Waited = "waited";

    /// <summary>The "failed" value.</summary>
    public const string Failed = "failed";

    /// <summary>Gets every value.</summary>
    public static IReadOnlyList<string> All { get; } = [Sent, Skipped, Executed, Waited, Failed];
}
