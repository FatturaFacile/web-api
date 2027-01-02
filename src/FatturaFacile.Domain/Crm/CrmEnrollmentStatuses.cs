// <copyright file="CrmEnrollmentStatuses.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Domain.Crm;

/// <summary>The statuses of an enrolment.</summary>
public static class CrmEnrollmentStatuses
{
    /// <summary>The "active" value.</summary>
    public const string Active = "active";

    /// <summary>The "completed" value.</summary>
    public const string Completed = "completed";

    /// <summary>The "exited" value.</summary>
    public const string Exited = "exited";

    /// <summary>Gets every value.</summary>
    public static IReadOnlyList<string> All { get; } = [Active, Completed, Exited];
}
