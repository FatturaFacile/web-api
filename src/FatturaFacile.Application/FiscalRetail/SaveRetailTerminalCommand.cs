// <copyright file="SaveRetailTerminalCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json.Serialization;
using MediatR;

namespace FatturaFacile.Application.FiscalRetail;

/// <summary>Registers a till or replaces its configuration.</summary>
public sealed record SaveRetailTerminalCommand : IRequest<RetailTerminalDto>
{
    /// <summary>Gets the till to change; none registers a new one.</summary>
    [JsonIgnore]
    public Guid? Id { get; init; }

    /// <summary>Gets the code; kept when omitted on a change.</summary>
    public string? TerminalCode { get; init; }

    /// <summary>Gets the name; kept when omitted on a change.</summary>
    public string? Name { get; init; }

    /// <summary>Gets the jurisdiction of a new till (CH or IT); by default the one of the tenant currency.</summary>
    public string? Jurisdiction { get; init; }

    /// <summary>Gets the channel: physical or web.</summary>
    public string? Channel { get; init; }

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
    public IReadOnlyList<string>? PaymentMethods { get; init; }

    /// <summary>Gets whether the till works offline.</summary>
    public bool? OfflineEnabled { get; init; }

    /// <summary>Gets the prefix of offline receipts.</summary>
    public string? ReceiptPrefix { get; init; }

    /// <summary>Gets whether the till is in use.</summary>
    public bool? IsActive { get; init; }
}
