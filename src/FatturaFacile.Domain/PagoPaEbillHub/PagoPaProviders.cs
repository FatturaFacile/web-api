// <copyright file="PagoPaProviders.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Domain.PagoPaEbillHub;

/// <summary>The providers a PagoPA configuration talks to.</summary>
public static class PagoPaProviders
{
    /// <summary>The deterministic in-process sandbox.</summary>
    public const string Sandbox = "sandbox";

    /// <summary>The HTTP services of the intermediary.</summary>
    public const string Http = "http";

    /// <summary>Gets every value.</summary>
    public static IReadOnlyList<string> All { get; } = [Sandbox, Http];
}
