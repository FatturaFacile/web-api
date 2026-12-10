// <copyright file="ClmObligationStatuses.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Domain.Clm;

/// <summary>
/// The states of a CLM contract obligation.
/// </summary>
public static class ClmObligationStatuses
{
    /// <summary>The value "Pending".</summary>
    public const string Pending = "Pending";

    /// <summary>The value "InProgress".</summary>
    public const string InProgress = "InProgress";

    /// <summary>The value "Completed".</summary>
    public const string Completed = "Completed";

    /// <summary>The value "Overdue".</summary>
    public const string Overdue = "Overdue";

    /// <summary>The value "Waived".</summary>
    public const string Waived = "Waived";

    /// <summary>Gets every accepted value.</summary>
    public static IReadOnlyList<string> All { get; } = [Pending, InProgress, Completed, Overdue, Waived];
}
