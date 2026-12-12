// <copyright file="LocalCarrierBooking.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using System.Net;
using System.Security.Cryptography;
using FatturaFacile.Application.Inventory.Carriers;
using FatturaFacile.Domain.Inventory;

namespace FatturaFacile.Application.Inventory.Shipments;

/// <summary>
/// The booking of a carrier with no API, such as the company's own vans or a local haulier (the legacy "LocalCarrierDriver"): the
/// tracking number and the label are made here, and the tracking events are entered by hand.
/// </summary>
public static class LocalCarrierBooking
{
    /// <summary>
    /// The label format of a local carrier.
    /// </summary>
    public const string LabelFormat = "html";

    private const string Alphabet = "ABCDEFGHIJKLMNOPQRSTUVWXYZ0123456789";

    /// <summary>
    /// Books a parcel with a local carrier.
    /// </summary>
    /// <param name="carrier">The carrier.</param>
    /// <param name="request">The parcel.</param>
    /// <returns>The tracking number and the HTML label.</returns>
    public static CarrierBooking Book(ShippingCarrier carrier, CarrierBookingRequest request)
    {
        ArgumentNullException.ThrowIfNull(carrier);
        ArgumentNullException.ThrowIfNull(request);
        var tracking = $"{carrier.Code.ToUpperInvariant()}-{RandomText(12)}";
        return new CarrierBooking(tracking, LabelFormat, Label(carrier, request, tracking));
    }

    /// <summary>
    /// Makes a random upper-case alphanumeric text.
    /// </summary>
    /// <param name="length">The number of characters.</param>
    /// <returns>The text.</returns>
    public static string RandomText(int length) => string.Create(length, length, static (span, _) =>
    {
        for (var index = 0; index < span.Length; index++)
        {
            span[index] = Alphabet[RandomNumberGenerator.GetInt32(Alphabet.Length)];
        }
    });

    private static string Label(ShippingCarrier carrier, CarrierBookingRequest request, string tracking)
    {
        var recipient = request.Recipient;
        var city = $"{recipient.PostalCode} {recipient.City}".Trim();
        var address = string.Join("<br>", new[] { recipient.Name, recipient.Address, city, recipient.Country }.Where(line => !string.IsNullOrEmpty(line)).Select(WebUtility.HtmlEncode));
        var weight = request.GrossWeightKg is { } kilos ? kilos.ToString("0.###", CultureInfo.InvariantCulture) : string.Empty;
        return $"<div class=\"shipping-label\"><h1>{WebUtility.HtmlEncode(carrier.Name)}</h1><p>{address}</p><p>{request.PackagesCount.ToString(CultureInfo.InvariantCulture)} pkg, {weight} kg</p><p>{WebUtility.HtmlEncode(tracking)}</p></div>";
    }
}
