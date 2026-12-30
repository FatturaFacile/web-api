// <copyright file="OaiEnvironments.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Domain.OpenApiInvoice;

/// <summary>The two hosts of the OpenAPI.com Invoice API.</summary>
public static class OaiEnvironments
{
    /// <summary>The sandbox.</summary>
    public const string Sandbox = "sandbox";

    /// <summary>The live service.</summary>
    public const string Production = "production";

    /// <summary>Gets all environments.</summary>
    public static IReadOnlyList<string> All { get; } = [Sandbox, Production];
}
