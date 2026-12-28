// <copyright file="InitiateTerminalPaymentCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json.Serialization;
using MediatR;

namespace FatturaFacile.Application.FiscalPrinters;

/// <summary>Sends the exact amount of a sale to the terminal of a device.</summary>
public sealed record InitiateTerminalPaymentCommand : IRequest<PaymentTerminalTransactionDto>
{
    /// <summary>Gets the device.</summary>
    [JsonPropertyName("fiscal_device_id")]
    public Guid? FiscalDeviceId { get; init; }

    /// <summary>Gets the till order.</summary>
    [JsonPropertyName("pos_order_id")]
    public Guid? PosOrderId { get; init; }

    /// <summary>Gets the amount.</summary>
    [JsonPropertyName("amount")]
    public decimal? Amount { get; init; }

    /// <summary>Gets the currency; the one of the country of the device when empty.</summary>
    [JsonPropertyName("currency")]
    public string? Currency { get; init; }
}
