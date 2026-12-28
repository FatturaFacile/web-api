// <copyright file="PaymentTerminalTransactionDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.FiscalPrinters;

/// <summary>A terminal payment; the raw exchange stays on the server.</summary>
public sealed record PaymentTerminalTransactionDto
{
    /// <summary>Gets the identifier.</summary>
    public Guid Id { get; init; }

    /// <summary>Gets the till order.</summary>
    public Guid? PosOrderId { get; init; }

    /// <summary>Gets the device.</summary>
    public Guid FiscalDeviceId { get; init; }

    /// <summary>Gets the provider.</summary>
    public string Provider { get; init; } = string.Empty;

    /// <summary>Gets the amount.</summary>
    public decimal Amount { get; init; }

    /// <summary>Gets the currency.</summary>
    public string Currency { get; init; } = string.Empty;

    /// <summary>Gets the state.</summary>
    public string Status { get; init; } = string.Empty;

    /// <summary>Gets the reference of the terminal.</summary>
    public string? TerminalReferenceId { get; init; }

    /// <summary>Gets the authorisation code.</summary>
    public string? AuthorizationCode { get; init; }

    /// <summary>Gets the masked card number.</summary>
    public string? MaskedPan { get; init; }

    /// <summary>Gets the card brand.</summary>
    public string? CardBrand { get; init; }

    /// <summary>Gets the TWINT QR payload.</summary>
    public string? QrPayload { get; init; }

    /// <summary>Gets when the payment ended.</summary>
    public DateTime? CompletedAt { get; init; }

    /// <summary>Gets a value indicating whether the state can never change again.</summary>
    public bool IsFinal { get; init; }

    /// <summary>Gets when the payment was started.</summary>
    public DateTime? CreatedAt { get; init; }
}
