// <copyright file="BuildTimeHost.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Reflection;

namespace FatturaFacile.Api.Hosting;

/// <summary>
/// Detects the build-time OpenAPI generator (Microsoft.Extensions.ApiDescription.Server), which boots the host only to read the
/// API description: nothing may touch a database in that mode.
/// </summary>
public static class BuildTimeHost
{
    /// <summary>Gets a value indicating whether the host was started by the OpenAPI document generator.</summary>
    public static bool IsDocumentGeneration { get; } =
        string.Equals(Assembly.GetEntryAssembly()?.GetName().Name, "GetDocument.Insider", StringComparison.Ordinal);
}
