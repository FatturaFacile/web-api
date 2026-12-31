// <copyright file="DeliveryStatuses.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Domain.Communication;

/// <summary>The outcomes of a delivery attempt.</summary>
public static class DeliveryStatuses
{
    /// <summary>The provider accepted the message.</summary>
    public const string Sent = "sent";

    /// <summary>Nothing left the application.</summary>
    public const string Simulated = "simulated";

    /// <summary>The message was not delivered.</summary>
    public const string Failed = "failed";

    /// <summary>Gets every status.</summary>
    public static IReadOnlyList<string> All { get; } = [Sent, Simulated, Failed];
}
