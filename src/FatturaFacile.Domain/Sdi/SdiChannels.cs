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
}
