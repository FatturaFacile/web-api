// <copyright file="CustomerReturnChannels.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Domain.Returns;

/// <summary>
/// The channels a customer return comes from (Laravel "CustomerReturn::Channels").
/// </summary>
public static class CustomerReturnChannels
{
    /// <summary>A member of the company entered the return.</summary>
    public const string Backoffice = "backoffice";

    /// <summary>A business customer asked for the return in the portal.</summary>
    public const string PortalB2B = "portal_b2b";

    /// <summary>A consumer asked for the return in the portal.</summary>
    public const string PortalB2C = "portal_b2c";

    /// <summary>Gets every channel.</summary>
    public static IReadOnlyList<string> All { get; } = [Backoffice, PortalB2B, PortalB2C];

    /// <summary>
    /// Determines whether a value is a channel.
    /// </summary>
    /// <param name="value">The value.</param>
    /// <returns><see langword="true"/> for a known channel.</returns>
    public static bool IsValid(string? value) => value is not null && All.Contains(value, StringComparer.Ordinal);
}
