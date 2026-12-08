// <copyright file="SdiSignatureModes.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Domain.Sdi;

/// <summary>
/// How the files of a tenant are signed.
/// </summary>
public static class SdiSignatureModes
{
    /// <summary>Not signed.</summary>
    public const string None = SdiConfiguration.NoSignature;

    /// <summary>Signed with a stored PKCS#12 certificate.</summary>
    public const string LocalPkcs12 = "local_pkcs12";

    /// <summary>Signed by a remote provider.</summary>
    public const string RemoteHsmProvider = "remote_hsm_provider";

    /// <summary>Gets every mode.</summary>
    public static IReadOnlyList<string> All { get; } = [None, LocalPkcs12, RemoteHsmProvider];
}
