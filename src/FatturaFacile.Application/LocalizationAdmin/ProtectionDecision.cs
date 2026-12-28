// <copyright file="ProtectionDecision.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.LocalizationAdmin;

/// <summary>The fiscal protection of a text.</summary>
/// <param name="Mode">"BLOCK", "WARN" or <see langword="null"/>.</param>
/// <param name="ReasonKey">The translation key of the reason.</param>
public sealed record ProtectionDecision(string? Mode, string? ReasonKey)
{
    /// <summary>Gets a value indicating whether the text may never be changed.</summary>
    public bool Blocks => string.Equals(Mode, TranslationProtection.Block, StringComparison.Ordinal);

    /// <summary>Gets a value indicating whether a change needs an acknowledgement.</summary>
    public bool NeedsAcknowledgement => string.Equals(Mode, TranslationProtection.Warn, StringComparison.Ordinal);
}
