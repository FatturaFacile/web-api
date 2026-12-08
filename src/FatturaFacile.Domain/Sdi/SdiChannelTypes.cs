// <copyright file="SdiChannelTypes.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Domain.Sdi;

/// <summary>
/// The kinds of channel an SDI configuration can state.
/// </summary>
public static class SdiChannelTypes
{
    /// <summary>Certified mail.</summary>
    public const string Pec = "pec";

    /// <summary>A web service accredited with SDI.</summary>
    public const string WebService = "webservice_sdi";

    /// <summary>The API of an intermediary.</summary>
    public const string Intermediary = "intermediary_api";

    /// <summary>Gets every kind.</summary>
    public static IReadOnlyList<string> All { get; } = [Pec, WebService, Intermediary];
}
