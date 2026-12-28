// <copyright file="RetailSyncConflictDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;

namespace FatturaFacile.Application.FiscalRetail;

/// <summary>An offline sale the server could not take in.</summary>
public sealed record RetailSyncConflictDto
{
    /// <summary>Gets the conflict.</summary>
    public Guid Id { get; init; }

    /// <summary>Gets the key of the till.</summary>
    public Guid ClientUuid { get; init; }

    /// <summary>Gets the till.</summary>
    public Guid? PosTerminalId { get; init; }

    /// <summary>Gets the reason code.</summary>
    public string Reason { get; init; } = string.Empty;

    /// <summary>Gets the explanation.</summary>
    public string Message { get; init; } = string.Empty;

    /// <summary>Gets the sale as the till sent it.</summary>
    public JsonElement Payload { get; init; }

    /// <summary>Gets how it was settled.</summary>
    public string? Resolution { get; init; }

    /// <summary>Gets when it was settled.</summary>
    public DateTime? ResolvedAt { get; init; }

    /// <summary>Gets when it arose.</summary>
    public DateTime? CreatedAt { get; init; }
}
