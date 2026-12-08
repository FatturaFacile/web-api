// <copyright file="SdiChannels.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Domain.Sdi;

/// <summary>
/// The channels a tenant can send its files through.
/// </summary>
public static class SdiChannels
{
    /// <summary>Certified mail.</summary>
    public const string Pec = "pec";

    /// <summary>The file is uploaded by hand to the portal.</summary>
    public const string Manual = "manual";

    /// <summary>Offline channel for development: nothing reaches SDI.</summary>
    public const string Local = "local";

    /// <summary>The Openapi.com intermediary.</summary>
    public const string Openapi = "openapi";

    /// <summary>The A-Cube intermediary.</summary>
    public const string Acube = "acube";

    /// <summary>The Invoicetronic intermediary.</summary>
    public const string Invoicetronic = "invoicetronic";

    /// <summary>The Aruba intermediary.</summary>
    public const string Aruba = "aruba";

    /// <summary>Gets every channel a tenant can choose.</summary>
    public static IReadOnlyList<string> All { get; } = [Pec, Openapi, Acube, Invoicetronic, Aruba, Manual, Local];

    /// <summary>
    /// Determines whether a channel relies on the credentials of an external API provider.
    /// </summary>
    /// <param name="channel">The channel.</param>
    /// <returns><see langword="true"/> for the intermediaries.</returns>
    public static bool IsApiProvider(string? channel) =>
        string.Equals(channel, Openapi, StringComparison.Ordinal)
        || string.Equals(channel, Acube, StringComparison.Ordinal)
        || string.Equals(channel, Invoicetronic, StringComparison.Ordinal)
        || string.Equals(channel, Aruba, StringComparison.Ordinal);
}
