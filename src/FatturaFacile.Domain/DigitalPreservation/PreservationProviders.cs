// <copyright file="PreservationProviders.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Domain.DigitalPreservation;

/// <summary>The conservators a company can hand its sealed batches to.</summary>
public static class PreservationProviders
{
    /// <summary>The local conservator: no external call, the receipt is computed locally.</summary>
    public const string Local = "local";

    /// <summary>Aruba (Italian accredited conservator).</summary>
    public const string Aruba = "aruba";

    /// <summary>InfoCert (Italian accredited conservator).</summary>
    public const string Infocert = "infocert";

    /// <summary>Namirial (Italian accredited conservator).</summary>
    public const string Namirial = "namirial";

    /// <summary>Swisscom (Swiss archive provider).</summary>
    public const string Swisscom = "swisscom";

    /// <summary>Gets every provider.</summary>
    public static IReadOnlyList<string> All { get; } = [Local, Aruba, Infocert, Namirial, Swisscom];
}
