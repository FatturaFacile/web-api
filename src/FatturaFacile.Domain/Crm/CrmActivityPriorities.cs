// <copyright file="CrmActivityPriorities.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Domain.Crm;

/// <summary>The priorities of a CRM activity.</summary>
public static class CrmActivityPriorities
{
    /// <summary>The "low" value.</summary>
    public const string Low = "low";

    /// <summary>The "medium" value.</summary>
    public const string Medium = "medium";

    /// <summary>The "high" value.</summary>
    public const string High = "high";

    /// <summary>The "urgent" value.</summary>
    public const string Urgent = "urgent";

    /// <summary>Gets every value.</summary>
    public static IReadOnlyList<string> All { get; } = [Low, Medium, High, Urgent];
}
