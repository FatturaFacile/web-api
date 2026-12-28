// <copyright file="FiscalReceiptInput.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.FiscalPrinters;

/// <summary>What the till sends to print a sale.</summary>
public record FiscalReceiptInput
{
    /// <summary>Gets the device.</summary>
    public Guid? FiscalDeviceId { get; init; }

    /// <summary>Gets the till order.</summary>
    public Guid? PosOrderId { get; init; }

    /// <summary>Gets the lines.</summary>
    public IReadOnlyList<ReceiptLineInput>? Lines { get; init; }

    /// <summary>Gets the cash share.</summary>
    public decimal? CashAmount { get; init; }

    /// <summary>Gets the electronic share.</summary>
    public decimal? ElectronicAmount { get; init; }

    /// <summary>Gets the lottery code.</summary>
    public string? LotteryCode { get; init; }

    /// <summary>Gets the customer tax code.</summary>
    public string? CustomerTaxId { get; init; }

    /// <summary>Gets the approved terminal payment.</summary>
    public Guid? PaymentTerminalTransactionId { get; init; }
}
