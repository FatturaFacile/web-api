// <copyright file="ServiceComponents.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Domain.Siem;

/// <summary>The components that report technical errors. "CoreApiLaravel" is the legacy wire value of the core API.</summary>
public static class ServiceComponents
{
    /// <summary>The "CoreApiLaravel" value.</summary>
    public const string CoreApiLaravel = "CoreApiLaravel";

    /// <summary>The "DotNetMicroservice" value.</summary>
    public const string DotNetMicroservice = "DotNetMicroservice";

    /// <summary>The "AngularWeb" value.</summary>
    public const string AngularWeb = "AngularWeb";

    /// <summary>The "WpfClient" value.</summary>
    public const string WpfClient = "WpfClient";

    /// <summary>The "FlutterMobile" value.</summary>
    public const string FlutterMobile = "FlutterMobile";

    /// <summary>The "QueueWorker" value.</summary>
    public const string QueueWorker = "QueueWorker";

    /// <summary>The longest value.</summary>
    public const int MaxLength = 40;

    /// <summary>Gets every value.</summary>
    public static IReadOnlyList<string> All { get; } = [CoreApiLaravel, DotNetMicroservice, AngularWeb, WpfClient, FlutterMobile, QueueWorker];
}
