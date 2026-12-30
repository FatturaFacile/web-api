// <copyright file="SuppressionReasons.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Domain.Communication;

/// <summary>Why a recipient gets nothing.</summary>
public static class SuppressionReasons
{
    /// <summary>No address for the channel.</summary>
    public const string NoAddress = "no_address";

    /// <summary>The contact opted out of the channel.</summary>
    public const string OptedOut = "opted_out";

    /// <summary>The consent was withdrawn.</summary>
    public const string ConsentWithdrawn = "consent_withdrawn";

    /// <summary>No consent was ever recorded.</summary>
    public const string NoConsent = "no_consent";
}
