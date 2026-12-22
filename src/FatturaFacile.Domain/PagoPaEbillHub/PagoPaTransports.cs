// <copyright file="PagoPaTransports.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Domain.PagoPaEbillHub;

/// <summary>The transports of the services of the PagoPA intermediary.</summary>
public static class PagoPaTransports
{
    /// <summary>REST and JSON.</summary>
    public const string Rest = "rest";

    /// <summary>SOAP.</summary>
    public const string Soap = "soap";

    /// <summary>Gets every value.</summary>
    public static IReadOnlyList<string> All { get; } = [Rest, Soap];
}
