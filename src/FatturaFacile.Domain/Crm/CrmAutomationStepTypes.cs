// <copyright file="CrmAutomationStepTypes.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Domain.Crm;

/// <summary>The kinds of a sequence step.</summary>
public static class CrmAutomationStepTypes
{
    /// <summary>The "email" value.</summary>
    public const string Email = "email";

    /// <summary>The "task" value.</summary>
    public const string Task = "task";

    /// <summary>The "wait" value.</summary>
    public const string Wait = "wait";

    /// <summary>Gets every value.</summary>
    public static IReadOnlyList<string> All { get; } = [Email, Task, Wait];
}
