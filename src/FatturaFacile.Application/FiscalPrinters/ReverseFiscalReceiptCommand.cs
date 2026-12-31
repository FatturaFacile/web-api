// <copyright file="ReverseFiscalReceiptCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json.Serialization;
using MediatR;

namespace FatturaFacile.Application.FiscalPrinters;

/// <summary>Voids a whole receipt, or returns all or some of its lines.</summary>
public sealed record ReverseFiscalReceiptCommand : IRequest<FiscalReceiptDto>
{
    /// <summary>Gets the lines returned; ignored by a void.</summary>
    public IReadOnlyList<ReceiptLineInput>? Lines { get; init; }

    /// <summary>Gets the reason.</summary>
    public string? Reason { get; init; }

    /// <summary>Gets the reversed receipt, from the route.</summary>
    [JsonIgnore]
    public Guid OriginalId { get; init; }

    /// <summary>Gets the kind of reversal, from the route.</summary>
    [JsonIgnore]
    public string DocumentType { get; init; } = string.Empty;

    /// <summary>Gets the required "Idempotency-Key" header.</summary>
    [JsonIgnore]
    public string? IdempotencyKey { get; init; }
}
