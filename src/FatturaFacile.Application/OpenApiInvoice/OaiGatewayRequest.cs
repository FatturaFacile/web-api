// <copyright file="OaiGatewayRequest.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using System.Text.Json.Nodes;
using FatturaFacile.Domain.OpenApiInvoice;

namespace FatturaFacile.Application.OpenApiInvoice;

/// <summary>One call of the API.</summary>
/// <param name="Method">The HTTP method.</param>
/// <param name="Path">The path, with escaped identifiers.</param>
/// <param name="LogPath">The path without identifiers, safe to log.</param>
/// <param name="Body">The JSON body.</param>
public sealed record OaiGatewayRequest(string Method, string Path, string LogPath, JsonObject? Body = null)
{
    private const string Mask = "{id}";
    private const string Cashiers = "/IT-cashiers";
    private const string StoreEvents = "/IT-store-events";
    private const string Ereporting = "/FR-ereporting";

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

    /// <summary>Replaces the cash registers of an Italian store.</summary>
    /// <param name="fiscalId">The fiscal identifier.</param>
    /// <param name="storeId">The store.</param>
    /// <param name="body">The cash registers.</param>
    /// <returns>The call.</returns>
    public static OaiGatewayRequest UpdateStore(string fiscalId, string storeId, JsonObject body) =>
        new("PATCH", StorePath(Uri.EscapeDataString(fiscalId), Uri.EscapeDataString(storeId)), StorePath(Mask, Mask), body);

    /// <summary>Renames a cash register.</summary>
    /// <param name="fiscalId">The fiscal identifier.</param>
    /// <param name="storeId">The store.</param>
    /// <param name="cashRegisterId">The cash register.</param>
    /// <param name="body">The label.</param>
    /// <returns>The call.</returns>
    public static OaiGatewayRequest UpdateCashRegister(string fiscalId, string storeId, string cashRegisterId, JsonObject body) => new(
        "PATCH",
        StorePath(Uri.EscapeDataString(fiscalId), Uri.EscapeDataString(storeId)) + "/cash_registers/" + Uri.EscapeDataString(cashRegisterId),
        StorePath(Mask, Mask) + "/cash_registers/" + Mask,
        body);

    /// <summary>Reads the Annuaire registration of a French company.</summary>
    /// <param name="fiscalId">The fiscal identifier.</param>
    /// <returns>The call.</returns>
    public static OaiGatewayRequest GetAnnuaire(string fiscalId) => Annuaire("GET", fiscalId, body: null);

    /// <summary>Registers a French company at the directory.</summary>
    /// <param name="fiscalId">The fiscal identifier.</param>
    /// <param name="body">The registration.</param>
    /// <returns>The call.</returns>
    public static OaiGatewayRequest UpdateAnnuaire(string fiscalId, JsonObject body) => Annuaire("PATCH", fiscalId, body);

    /// <summary>Removes a French company from the directory.</summary>
    /// <param name="fiscalId">The fiscal identifier.</param>
    /// <returns>The call.</returns>
    public static OaiGatewayRequest DeleteAnnuaire(string fiscalId) => Annuaire("DELETE", fiscalId, body: null);

    /// <summary>Lists the cashiers.</summary>
    /// <returns>The call.</returns>
    public static OaiGatewayRequest ListCashiers() => new("GET", Cashiers, Cashiers);

    /// <summary>Creates a cashier.</summary>
    /// <param name="body">The cashier.</param>
    /// <returns>The call.</returns>
    public static OaiGatewayRequest CreateCashier(JsonObject body) => new("POST", Cashiers, Cashiers, body);

    /// <summary>Reads a cashier.</summary>
    /// <param name="id">The identifier at the service.</param>
    /// <returns>The call.</returns>
    public static OaiGatewayRequest GetCashier(string id) => new("GET", Cashiers + "/" + Uri.EscapeDataString(id), Cashiers + "/" + Mask);

    /// <summary>Deletes a cashier.</summary>
    /// <param name="id">The identifier at the service.</param>
    /// <returns>The call.</returns>
    public static OaiGatewayRequest DeleteCashier(string id) => new("DELETE", Cashiers + "/" + Uri.EscapeDataString(id), Cashiers + "/" + Mask);

    /// <summary>Discards a store.</summary>
    /// <param name="id">The store at the service.</param>
    /// <param name="body">The payload.</param>
    /// <returns>The call.</returns>
    public static OaiGatewayRequest DiscardStore(string id, JsonObject body) =>
        Store("DELETE", id, string.Empty, body);

    /// <summary>Activates a store.</summary>
    /// <param name="id">The store at the service.</param>
    /// <param name="body">The payload.</param>
    /// <returns>The call.</returns>
    public static OaiGatewayRequest ActivateStore(string id, JsonObject body) =>
        Store("PATCH", id, string.Empty, body);

    /// <summary>Runs a store action.</summary>
    /// <param name="id">The store at the service.</param>
    /// <param name="action">The action.</param>
    /// <param name="body">The payload.</param>
    /// <returns>The call.</returns>
    public static OaiGatewayRequest StoreAction(string id, string action, JsonObject body) =>
        Store("POST", id, "/" + Uri.EscapeDataString(action), body);

    /// <summary>Lists the store events.</summary>
    /// <param name="storeId">The store.</param>
    /// <param name="fiscalId">The company.</param>
    /// <param name="skip">The rows to skip.</param>
    /// <param name="limit">The rows to take.</param>
    /// <returns>The call.</returns>
    public static OaiGatewayRequest ListStoreEvents(string? storeId, string? fiscalId, int skip, int limit) =>
        Paged(StoreEvents, skip, limit, ("store_id", storeId), ("fiscal_id", fiscalId));

    /// <summary>Submits a French report.</summary>
    /// <param name="body">The report.</param>
    /// <returns>The call.</returns>
    public static OaiGatewayRequest CreateEreport(JsonObject body) =>
        new("POST", Ereporting, Ereporting, body);

    /// <summary>Lists the French reports.</summary>
    /// <param name="fiscalId">The company.</param>
    /// <param name="state">The state.</param>
    /// <param name="type">The type.</param>
    /// <param name="kind">The kind.</param>
    /// <param name="skip">The rows to skip.</param>
    /// <param name="limit">The rows to take.</param>
    /// <returns>The call.</returns>
    public static OaiGatewayRequest ListEreports(string? fiscalId, string? state, string? type, string? kind, int skip, int limit) =>
        Paged(Ereporting, skip, limit, ("fiscal_id", fiscalId), ("state", state), ("type", type), ("kind", kind));

    /// <summary>Reads a French report.</summary>
    /// <param name="id">The identifier at the service.</param>
    /// <returns>The call.</returns>
    public static OaiGatewayRequest GetEreport(string id) =>
        new("GET", Ereporting + "/" + Uri.EscapeDataString(id), Ereporting + "/" + Mask);

    /// <summary>Tells an invoice was paid.</summary>
    /// <param name="body">The invoice.</param>
    /// <returns>The call.</returns>
    public static OaiGatewayRequest CreatePaymentNotification(JsonObject body) =>
        new("POST", "/FR-payment-notifications", "/FR-payment-notifications", body);

    private static OaiGatewayRequest Store(string method, string id, string suffix, JsonObject body) =>
        new(method, "/IT-store/" + Uri.EscapeDataString(id) + suffix, "/IT-store/" + Mask + suffix, body);

    private static OaiGatewayRequest Paged(string path, int skip, int limit, params (string Name, string? Value)[] filters)
    {
        var query = filters.Where(f => !string.IsNullOrEmpty(f.Value)).Select(f => f.Name + "=" + Uri.EscapeDataString(f.Value!))
            .Append("skip=" + skip.ToString(CultureInfo.InvariantCulture))
            .Append("limit=" + limit.ToString(CultureInfo.InvariantCulture));
        return new OaiGatewayRequest("GET", path + "?" + string.Join('&', query), path);
    }

    private static string StorePath(string fiscalId, string storeId) => Configurations(OaiCountries.Italy) + "/" + fiscalId + "/stores/" + storeId;

    private static OaiGatewayRequest Annuaire(string method, string fiscalId, JsonObject? body) => new(
        method,
        Configurations(OaiCountries.France) + "/" + Uri.EscapeDataString(fiscalId) + "/annuaire",
        Configurations(OaiCountries.France) + "/" + Mask + "/annuaire",
        body);

    private static string Configurations(string country) => "/" + country + "-configurations";

    private static OaiGatewayRequest One(string method, string country, string fiscalId, JsonObject? body) =>
        new(method, Configurations(country) + "/" + Uri.EscapeDataString(fiscalId), Configurations(country) + "/" + Mask, body);
}
