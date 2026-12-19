// <copyright file="SignatureProviders.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Domain.ElectronicSignature;

/// <summary>The signature engines an envelope can use.</summary>
public static class SignatureProviders
{
    /// <summary>The built-in engine of the platform.</summary>
    public const string Native = "native";

    /// <summary>The Swisscom trust service.</summary>
    public const string Swisscom = "swisscom";

    /// <summary>The InfoCert trust service.</summary>
    public const string InfoCert = "infocert";

    /// <summary>The Namirial trust service.</summary>
    public const string Namirial = "namirial";

    /// <summary>The Skribble trust service.</summary>
    public const string Skribble = "skribble";

    /// <summary>The DeepSign trust service.</summary>
    public const string DeepSign = "deepsign";

    /// <summary>The Aruba trust service.</summary>
    public const string Aruba = "aruba";

    /// <summary>Gets every accepted value.</summary>
    public static IReadOnlyList<string> All { get; } = [Native, Swisscom, InfoCert, Namirial, Skribble, DeepSign, Aruba];

    /// <summary>Gets the engines of this platform that can run a signature today: only the built-in one.</summary>
    public static IReadOnlyList<string> Operational { get; } = [Native];
}
