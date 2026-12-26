// <copyright file="OaiGatewayRequest.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json.Nodes;

namespace FatturaFacile.Application.OpenApiInvoice;

/// <summary>One call of the API.</summary>
/// <param name="Method">The HTTP method.</param>
/// <param name="Path">The path, with escaped identifiers.</param>
/// <param name="LogPath">The path without identifiers, safe to log.</param>
/// <param name="Body">The JSON body.</param>
public sealed record OaiGatewayRequest(string Method, string Path, string LogPath, JsonObject? Body = null)
{
    private const string Mask = "{id}";

    /// <summary>Lists the company configurations of a country.</summary>
    /// <param name="country">The country.</param>
    /// <returns>The call.</returns>
    public static OaiGatewayRequest ListConfigurations(string country) => new("GET", Configurations(country), Configurations(country));

    /// <summary>Registers a company.</summary>
    /// <param name="country">The country.</param>
    /// <param name="body">The payload.</param>
    /// <returns>The call.</returns>
    public static OaiGatewayRequest CreateConfiguration(string country, JsonObject body) => new("POST", Configurations(country), Configurations(country), body);

    /// <summary>Reads a configuration.</summary>
    /// <param name="country">The country.</param>
    /// <param name="fiscalId">The fiscal identifier.</param>
    /// <returns>The call.</returns>
    public static OaiGatewayRequest GetConfiguration(string country, string fiscalId) => One("GET", country, fiscalId, body: null);

    /// <summary>Changes a configuration.</summary>
    /// <param name="country">The country.</param>
    /// <param name="fiscalId">The fiscal identifier.</param>
    /// <param name="body">The changes.</param>
    /// <returns>The call.</returns>
    public static OaiGatewayRequest UpdateConfiguration(string country, string fiscalId, JsonObject body) => One("PATCH", country, fiscalId, body);

    /// <summary>Deletes a configuration.</summary>
    /// <param name="country">The country.</param>
    /// <param name="fiscalId">The fiscal identifier.</param>
    /// <returns>The call.</returns>
    public static OaiGatewayRequest DeleteConfiguration(string country, string fiscalId) => One("DELETE", country, fiscalId, body: null);

    private static string Configurations(string country) => "/" + country + "-configurations";

    private static OaiGatewayRequest One(string method, string country, string fiscalId, JsonObject? body) =>
        new(method, Configurations(country) + "/" + Uri.EscapeDataString(fiscalId), Configurations(country) + "/" + Mask, body);
}
