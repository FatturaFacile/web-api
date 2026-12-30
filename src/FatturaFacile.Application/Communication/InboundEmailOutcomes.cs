// <copyright file="InboundEmailOutcomes.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Communication;

/// <summary>What happened to an inbound e-mail webhook call.</summary>
public static class InboundEmailOutcomes
{
    /// <summary>The message was recorded.</summary>
    public const string Accepted = "accepted";

    /// <summary>No enabled e-mail channel with an inbound secret has this id.</summary>
    public const string UnknownChannel = "unknown_channel";

    /// <summary>The signature or its time is not valid.</summary>
    public const string InvalidSignature = "invalid_signature";
}
