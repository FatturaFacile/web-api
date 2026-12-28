// <copyright file="RetailTerminalDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.FiscalRetail;

/// <summary>A till and its configuration.</summary>
public sealed record RetailTerminalDto
{
    /// <summary>Gets the till.</summary>
    public Guid Id { get; init; }

    /// <summary>Gets the code.</summary>
    public string TerminalCode { get; init; } = string.Empty;

    /// <summary>Gets the name.</summary>
    public string Name { get; init; } = string.Empty;

    /// <summary>Gets the jurisdiction.</summary>
    public string Jurisdiction { get; init; } = string.Empty;

    /// <summary>Gets the channel.</summary>
    public string Channel { get; init; } = string.Empty;

    /// <summary>Gets the branch.</summary>
    public string? BranchName { get; init; }

    /// <summary>Gets the warehouse.</summary>
    public Guid? WarehouseId { get; init; }

    /// <summary>Gets the price list.</summary>
    public Guid? PriceListId { get; init; }

    /// <summary>Gets the hardware serial number.</summary>
    public string? HardwareSerial { get; init; }

    /// <summary>Gets the serial number of the telematic recorder.</summary>
    public string? RtSerialNumber { get; init; }

    /// <summary>Gets the fiscal printer model.</summary>
    public string? FiscalPrinterModel { get; init; }

    /// <summary>Gets the payment terminal provider.</summary>
    public string? PaymentTerminalProvider { get; init; }

    /// <summary>Gets the accepted payment methods.</summary>
    public IReadOnlyList<string> PaymentMethods { get; init; } = [];

    /// <summary>Gets a value indicating whether the till works offline.</summary>
    public bool OfflineEnabled { get; init; }

    /// <summary>Gets the prefix of offline receipts.</summary>
    public string? ReceiptPrefix { get; init; }

    /// <summary>Gets a value indicating whether the till is in use.</summary>
    public bool IsActive { get; init; }
}
