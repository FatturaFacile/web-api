// <copyright file="OverrideVerdict.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.LocalizationAdmin;

/// <summary>The outcome of the checks of one company text.</summary>
/// <param name="ResourceKey">The key.</param>
/// <param name="LocaleCode">The locale.</param>
/// <param name="Value">The text.</param>
/// <param name="Status">"valid", "warning" or "rejected".</param>
/// <param name="Reason">The rejection reason.</param>
/// <param name="Errors">The placeholder problems.</param>
/// <param name="FiscalProtectionMode">"BLOCK", "WARN" or <see langword="null"/>.</param>
/// <param name="ProtectionReasonKey">The reason of the protection.</param>
/// <param name="ModuleScope">The module of the key.</param>
/// <param name="DefaultSystemValue">The system text.</param>
public sealed record OverrideVerdict(
    string ResourceKey,
    string LocaleCode,
    string Value,
    string Status,
    string? Reason,
    IReadOnlyList<string> Errors,
    string? FiscalProtectionMode,
    string? ProtectionReasonKey,
    string ModuleScope,
    string? DefaultSystemValue)
{
    /// <summary>The text is accepted.</summary>
    public const string Valid = "valid";

    /// <summary>The text is accepted but touches a fiscal label.</summary>
    public const string Warning = "warning";

    /// <summary>The text is refused.</summary>
    public const string Rejected = "rejected";

    /// <summary>Gets a value indicating whether the text may be saved.</summary>
    public bool WillApply => !string.Equals(Status, Rejected, StringComparison.Ordinal);
}
