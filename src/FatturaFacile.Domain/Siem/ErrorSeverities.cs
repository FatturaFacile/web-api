// <copyright file="ErrorSeverities.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Domain.Siem;

/// <summary>The severities of a technical error.</summary>
public static class ErrorSeverities
{
    /// <summary>The "Warning" value.</summary>
    public const string Warning = "Warning";

    /// <summary>The "Error" value.</summary>
    public const string Error = "Error";

    /// <summary>The "Critical" value.</summary>
    public const string Critical = "Critical";

    /// <summary>The longest value.</summary>
    public const int MaxLength = 40;

    /// <summary>Gets every value.</summary>
    public static IReadOnlyList<string> All { get; } = [Warning, Error, Critical];
}
