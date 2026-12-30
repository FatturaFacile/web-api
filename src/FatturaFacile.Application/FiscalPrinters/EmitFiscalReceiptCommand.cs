// <copyright file="EmitFiscalReceiptCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json.Serialization;
using MediatR;

namespace FatturaFacile.Application.FiscalPrinters;

/// <summary>Prints a sale receipt.</summary>
public sealed record EmitFiscalReceiptCommand : FiscalReceiptInput, IRequest<FiscalReceiptDto>
{
    /// <summary>Gets the required "Idempotency-Key" header.</summary>
    [JsonIgnore]
    public string? IdempotencyKey { get; init; }
}
