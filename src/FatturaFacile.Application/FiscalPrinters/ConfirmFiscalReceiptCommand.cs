// <copyright file="ConfirmFiscalReceiptCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json.Serialization;
using MediatR;

namespace FatturaFacile.Application.FiscalPrinters;

/// <summary>Records what the printer answered for a pending receipt.</summary>
public sealed record ConfirmFiscalReceiptCommand : IRequest<FiscalReceiptDto>
{
    /// <summary>Gets the raw answer.</summary>
    public string? RawDeviceResponse { get; init; }

    /// <summary>Gets the receipt, from the route.</summary>
    [JsonIgnore]
    public Guid Id { get; init; }
}
