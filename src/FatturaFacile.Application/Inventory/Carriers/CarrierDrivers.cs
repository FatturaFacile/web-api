// <copyright file="CarrierDrivers.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Inventory.Carriers;

/// <summary>
/// The catalogue of the carrier drivers (the legacy "ShippingManager"): the own transport and the carriers with an API.
/// </summary>
public static class CarrierDrivers
{
    /// <summary>
    /// The driver of the own transport, which needs no API.
    /// </summary>
    public const string Local = "local";

    /// <summary>
    /// The key of the sender among the credentials of a carrier.
    /// </summary>
    public const string SenderKey = "sender";

    /// <summary>
    /// The keys of the address of the sender.
    /// </summary>
    public static readonly IReadOnlyList<string> SenderKeys = ["name", "street", "zip_code", "city", "country_code", "phone", "email"];

    private static readonly string[] LabelFormats = ["pdf", "zpl", "png"];

    private static readonly CarrierDriverField[] CommonFields =
    [
        Optional("base_url", "url"),
        Optional("service_code", "text"),
        new("label_format", "select", Required: false, LabelFormats),
    ];

    private static readonly CarrierDriverDefinition[] All =
    [
        new(Local, "Own transport", [], Sender: false, Capabilities(rates: false, cancel: false, "html")),
        new(
            "dpd_ch",
            "DPD Switzerland",
            [Mandatory("username", "text"), Mandatory("password", "secret"), Optional("service_code", "text"), Optional("base_url", "url")],
            Sender: true,
            Capabilities(rates: false, cancel: false, "pdf")),
        new(
            "swiss_post",
            "Swiss Post",
            [Mandatory("client_id", "text"), Mandatory("client_secret", "secret"), Optional("domicile_post_office", "text"), new("language", "select", Required: false, ["DE", "FR", "IT", "EN"]), .. CommonFields],
            Sender: true,
            Capabilities(rates: false, cancel: false, "pdf", "zpl")),
        new(
            "dhl",
            "DHL Express",
            [Mandatory("api_key", "text"), Mandatory("api_secret", "secret"), Optional("content_description", "text"), .. CommonFields],
            Sender: true,
            Capabilities(rates: true, cancel: false, "pdf", "zpl")),
        new(
            "ups",
            "UPS",
            [Mandatory("client_id", "text"), Mandatory("client_secret", "secret"), .. CommonFields],
            Sender: true,
            Capabilities(rates: true, cancel: true, "png", "zpl")),
        new(
            "fedex",
            "FedEx",
            [Mandatory("client_id", "text"), Mandatory("client_secret", "secret"), .. CommonFields],
            Sender: true,
            Capabilities(rates: true, cancel: true, "pdf", "zpl", "png")),
        new(
            "brt",
            "BRT",
            [Mandatory("user_id", "text"), Mandatory("password", "secret"), Mandatory("departure_depot", "text"), .. CommonFields],
            Sender: true,
            Capabilities(rates: false, cancel: true, "pdf", "zpl")),
        new(
            "gls",
            "GLS",
            [Mandatory("username", "text"), Mandatory("password", "secret"), .. CommonFields],
            Sender: true,
            Capabilities(rates: false, cancel: true, "pdf", "zpl")),
        new(
            "sda",
            "SDA",
            [Mandatory("username", "text"), Mandatory("password", "secret"), .. CommonFields],
            Sender: true,
            Capabilities(rates: false, cancel: true, "pdf", "zpl")),
    ];

    /// <summary>
    /// Gets the definitions of every driver, in the order the settings screen lists them.
    /// </summary>
    public static IReadOnlyList<CarrierDriverDefinition> Definitions => All;

    /// <summary>
    /// Gets the label formats a booking can ask a carrier for.
    /// </summary>
    public static IReadOnlyList<string> BookableLabelFormats => LabelFormats;

    /// <summary>
    /// Gets the codes of the drivers.
    /// </summary>
    public static IReadOnlyList<string> Names { get; } = [.. All.Select(d => d.Driver)];

    /// <summary>
    /// Finds the definition of a driver.
    /// </summary>
    /// <param name="driver">The driver code.</param>
    /// <returns>The definition, or <see langword="null"/> for an unknown driver.</returns>
    public static CarrierDriverDefinition? Find(string? driver) => All.FirstOrDefault(d => string.Equals(d.Driver, driver, StringComparison.Ordinal));

    /// <summary>
    /// Gets the credential keys a driver accepts.
    /// </summary>
    /// <param name="driver">The driver code.</param>
    /// <returns>The keys, or <see langword="null"/> when the driver takes any (the own transport keeps free-form notes) or is unknown.</returns>
    public static IReadOnlyList<string>? CredentialKeys(string? driver)
    {
        var definition = Find(driver);
        if (definition is null || string.Equals(definition.Driver, Local, StringComparison.Ordinal))
        {
            return null;
        }

        var keys = definition.Fields.Select(f => f.Key).ToList();
        if (definition.Sender)
        {
            keys.Add(SenderKey);
        }

        return keys;
    }

    private static CarrierDriverField Mandatory(string key, string type) => new(key, type, Required: true);

    private static CarrierDriverField Optional(string key, string type) => new(key, type, Required: false);

    private static CarrierDriverCapabilities Capabilities(bool rates, bool cancel, params string[] labelFormats) => new(rates, cancel, labelFormats);
}
