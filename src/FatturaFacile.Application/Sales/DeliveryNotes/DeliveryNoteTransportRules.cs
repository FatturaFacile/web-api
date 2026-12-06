// <copyright file="DeliveryNoteTransportRules.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using FatturaFacile.Domain.Sales;
using FluentValidation;

namespace FatturaFacile.Application.Sales.DeliveryNotes;

/// <summary>
/// The rules of the transport data and of the shipped quantities of a delivery note request (Laravel
/// "ConvertToDeliveryNoteRequest"). The warehouse is checked against the warehouses of the tenant by the validators of the
/// commands (see <see cref="Inventory.Warehouses.WarehouseRuleExtensions"/>).
/// </summary>
public static class DeliveryNoteTransportRules
{
    private const int QuantityDecimals = 4;
    private const int GrossWeightDecimals = 2;
    private const int NetWeightDecimals = 3;
    private const decimal MaxGrossWeight = 99_999_999m;

    /// <summary>
    /// Adds a failure for every rule the transport data breaks.
    /// </summary>
    /// <typeparam name="T">The validated command type.</typeparam>
    /// <param name="transport">The transport data.</param>
    /// <param name="context">The validation context.</param>
    public static void Validate<T>(DeliveryNoteTransport transport, ValidationContext<T> context)
    {
        ArgumentNullException.ThrowIfNull(transport);
        ArgumentNullException.ThrowIfNull(context);
        CheckText(context, "transport_reason", transport.TransportReason, 100);
        CheckText(context, "goods_appearance", transport.GoodsAppearance, 100);
        CheckText(context, "carrier_name", transport.CarrierName, 255);
        CheckText(context, "carrier_license_plate", transport.CarrierLicensePlate, 30);
        CheckText(context, "shipping_terms", transport.ShippingTerms, 100);
        CheckText(context, "courier", transport.Courier, 255);
        CheckText(context, "tracking_number", transport.TrackingNumber, 100);
        CheckText(context, "shipping_address", transport.ShippingAddress, DeliveryNote.ShippingAddressMaxLength);
        CheckText(context, "notes", transport.Notes, 2000);
        if (transport.PackagesCount is < 1)
        {
            context.AddFailure("packages_count", "The packages count field must be at least 1.");
        }

        CheckWeight(context, "gross_weight_kg", transport.GrossWeightKg, MaxGrossWeight, GrossWeightDecimals);
        CheckWeight(context, "net_weight_kg", transport.NetWeightKg, max: null, NetWeightDecimals);
        if (transport.TransportBy is not null && !DeliveryNote.IsTransportParty(transport.TransportBy))
        {
            context.AddFailure("transport_by", "The selected transport by is invalid.");
        }
    }

    /// <summary>
    /// Adds a failure when a shipped quantity is not greater than zero or has more than four decimals.
    /// </summary>
    /// <typeparam name="T">The validated command type.</typeparam>
    /// <param name="context">The validation context.</param>
    /// <param name="key">The error key of the quantity ("lines.0", "lines.{lineId}").</param>
    /// <param name="quantity">The quantity.</param>
    public static void CheckQuantity<T>(ValidationContext<T> context, string key, decimal quantity)
    {
        ArgumentNullException.ThrowIfNull(context);
        ArgumentNullException.ThrowIfNull(key);
        if (quantity <= 0)
        {
            context.AddFailure(key, $"The {key} field must be greater than 0.");
        }
        else if (HasMoreDecimals(quantity, QuantityDecimals))
        {
            context.AddFailure(key, $"The {key} field must have 0-{QuantityDecimals.ToString(CultureInfo.InvariantCulture)} decimal places.");
        }
    }

    private static void CheckText<T>(ValidationContext<T> context, string field, string? value, int max)
    {
        if (value is not null && value.Length > max)
        {
            context.AddFailure(field, $"The {field.Replace('_', ' ')} field must not be greater than {max.ToString(CultureInfo.InvariantCulture)} characters.");
        }
    }

    private static void CheckWeight<T>(ValidationContext<T> context, string field, decimal? value, decimal? max, int decimals)
    {
        if (value is not { } weight)
        {
            return;
        }

        var label = field.Replace('_', ' ');
        if (weight < 0)
        {
            context.AddFailure(field, $"The {label} field must be at least 0.");
        }
        else if (max is { } limit && weight > limit)
        {
            context.AddFailure(field, $"The {label} field must not be greater than {limit.ToString(CultureInfo.InvariantCulture)}.");
        }
        else if (HasMoreDecimals(weight, decimals))
        {
            context.AddFailure(field, $"The {label} field must have 0-{decimals.ToString(CultureInfo.InvariantCulture)} decimal places.");
        }
    }

    private static bool HasMoreDecimals(decimal value, int decimals) => decimal.Round(value, decimals, MidpointRounding.AwayFromZero) != value;
}
