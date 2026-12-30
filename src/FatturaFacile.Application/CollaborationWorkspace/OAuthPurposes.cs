// <copyright file="OAuthPurposes.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.CollaborationWorkspace;

/// <summary>Why a consent is asked.</summary>
public static class OAuthPurposes
{
    /// <summary>An administrator connects the workspace of the company.</summary>
    public const string Workspace = "workspace";

    /// <summary>A member links the personal account.</summary>
    public const string Identity = "identity";

    /// <summary>Determines whether the value is a purpose; blank means the workspace.</summary>
    /// <param name="value">The value.</param>
    /// <returns>True when known or blank.</returns>
    public static bool IsValid(string? value) => string.IsNullOrEmpty(value)
        || string.Equals(value, Workspace, StringComparison.Ordinal)
        || string.Equals(value, Identity, StringComparison.Ordinal);

    /// <summary>Gets the purpose of a value.</summary>
    /// <param name="value">The value.</param>
    /// <returns>The identity purpose when asked, otherwise the workspace one.</returns>
    public static string Of(string? value) => string.Equals(value, Identity, StringComparison.Ordinal) ? Identity : Workspace;
}
