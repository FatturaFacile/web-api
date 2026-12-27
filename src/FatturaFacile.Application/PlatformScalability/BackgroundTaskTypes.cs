// <copyright file="BackgroundTaskTypes.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.PlatformScalability;

/// <summary>The kinds of background tasks and the modules that guard them.</summary>
public static class BackgroundTaskTypes
{
    /// <summary>A dataset export.</summary>
    public const string Export = "export";

    /// <summary>The prefix of the imports.</summary>
    public const string ImportPrefix = "import.";

    /// <summary>Gets the import targets.</summary>
    public static IReadOnlyList<string> ImportTargets { get; } = ["contacts", "products"];

    /// <summary>The module that owns the records of an import target.</summary>
    /// <param name="target">The target.</param>
    /// <returns>The module code.</returns>
    public static string ImportModule(string target) => string.Equals(target, "products", StringComparison.Ordinal) ? "inventory" : "crm";
}
