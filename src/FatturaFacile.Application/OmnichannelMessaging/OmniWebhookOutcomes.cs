// <copyright file="OmniWebhookOutcomes.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.OmnichannelMessaging;

/// <summary>What happened to a callback.</summary>
public static class OmniWebhookOutcomes
{
    /// <summary>The callback was applied.</summary>
    public const string Accepted = "accepted";

    /// <summary>No active account answers this address.</summary>
    public const string UnknownAccount = "unknown_account";

    /// <summary>The proof is missing or wrong.</summary>
    public const string InvalidSignature = "invalid_signature";
}
