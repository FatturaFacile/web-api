// <copyright file="CrmActivityTypes.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Domain.Crm;

/// <summary>The types of a CRM activity.</summary>
public static class CrmActivityTypes
{
    /// <summary>The "task" value.</summary>
    public const string Task = "task";

    /// <summary>The "call" value.</summary>
    public const string Call = "call";

    /// <summary>The "meeting" value.</summary>
    public const string Meeting = "meeting";

    /// <summary>The "note" value.</summary>
    public const string Note = "note";

    /// <summary>The "email" value.</summary>
    public const string Email = "email";

    /// <summary>The "follow_up" value.</summary>
    public const string FollowUp = "follow_up";

    /// <summary>Gets every value.</summary>
    public static IReadOnlyList<string> All { get; } = [Task, Call, Meeting, Note, Email, FollowUp];
}
