// <copyright file="ClientPlatforms.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Domain.Siem;

/// <summary>The kinds of client that open a session.</summary>
public static class ClientPlatforms
{
    /// <summary>The "Web" value.</summary>
    public const string Web = "Web";

    /// <summary>The "WpfDesktop" value.</summary>
    public const string WpfDesktop = "WpfDesktop";

    /// <summary>The "FlutterMobile" value.</summary>
    public const string FlutterMobile = "FlutterMobile";

    /// <summary>The "PublicApi" value.</summary>
    public const string PublicApi = "PublicApi";

    /// <summary>The longest value.</summary>
    public const int MaxLength = 40;

    /// <summary>Gets every value.</summary>
    public static IReadOnlyList<string> All { get; } = [Web, WpfDesktop, FlutterMobile, PublicApi];
}
