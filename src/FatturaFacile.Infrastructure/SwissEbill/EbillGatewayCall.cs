// <copyright file="EbillGatewayCall.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Infrastructure.SwissEbill;

/// <summary>
/// One operation of the HTTP gateway, expressed for both REST and SOAP.
/// </summary>
/// <param name="Operation">The SOAP operation.</param>
/// <param name="Method">The REST method.</param>
/// <param name="Path">The REST path.</param>
public sealed record EbillGatewayCall(string Operation, HttpMethod Method, string Path)
{
    /// <summary>Gets the REST query string, also sent as SOAP arguments.</summary>
    public IReadOnlyDictionary<string, string> Query { get; init; } = new Dictionary<string, string>(StringComparer.Ordinal);

    /// <summary>Gets the arguments only SOAP needs, because REST carries them in the path.</summary>
    public IReadOnlyDictionary<string, string> SoapArguments { get; init; } = new Dictionary<string, string>(StringComparer.Ordinal);

    /// <summary>Gets the invoice XML.</summary>
    public string? Body { get; init; }

    /// <summary>Gets the additional headers.</summary>
    public IReadOnlyDictionary<string, string> Headers { get; init; } = new Dictionary<string, string>(StringComparer.Ordinal);
}
