// <copyright file="TerminalOutcome.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.FiscalPrinters;

/// <summary>What a terminal reports about a payment; empty values leave the stored ones.</summary>
/// <param name="Status">The state.</param>
public sealed record TerminalOutcome(string Status)
{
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

    /// <summary>Gets the raw request.</summary>
    public string? RawRequest { get; init; }

    /// <summary>Gets the raw answer.</summary>
    public string? RawResponse { get; init; }
}
