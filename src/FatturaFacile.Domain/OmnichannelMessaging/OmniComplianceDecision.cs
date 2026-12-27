// <copyright file="OmniComplianceDecision.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Domain.OmnichannelMessaging;

/// <summary>The verdict of a telecom strategy.</summary>
/// <param name="Reason">The refusal reason, or null when allowed.</param>
/// <param name="Warnings">The warnings.</param>
/// <param name="SenderOverride">The SMS sender to use instead of the one of the account.</param>
public sealed record OmniComplianceDecision(string? Reason, IReadOnlyList<string> Warnings, string? SenderOverride)
{
    /// <summary>Gets a value indicating whether the message may leave.</summary>
    public bool Allowed => Reason is null;

    /// <summary>An allowing verdict.</summary>
    /// <param name="warnings">The warnings.</param>
    /// <param name="sender">The sender override.</param>
    /// <returns>The verdict.</returns>
    public static OmniComplianceDecision Allow(IReadOnlyList<string>? warnings = null, string? sender = null) => new(Reason: null, warnings ?? [], sender);

    /// <summary>A refusing verdict.</summary>
    /// <param name="reason">The reason.</param>
    /// <param name="warnings">The warnings.</param>
    /// <returns>The verdict.</returns>
    public static OmniComplianceDecision Block(string reason, params string[] warnings) => new(reason, warnings, SenderOverride: null);
}
