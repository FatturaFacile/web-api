// <copyright file="SdiInboundLogDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;

namespace FatturaFacile.Application.Sdi.Channels;

/// <summary>
/// A quarantined inbound message, without its original content.
/// </summary>
/// <param name="Id">The identifier.</param>
/// <param name="TenantId">The tenant.</param>
/// <param name="InvoiceId">The invoice it concerns.</param>
/// <param name="Provider">The channel.</param>
/// <param name="EventType">The kind of event.</param>
/// <param name="SdiUuid">The identifier of the transmission.</param>
/// <param name="Fingerprint">The fingerprint of the delivery.</param>
/// <param name="Payload">What is known about the message.</param>
/// <param name="Status">The status.</param>
/// <param name="Error">Why it was refused.</param>
/// <param name="ProcessedAt">When it was processed.</param>
/// <param name="SourceReference">Where it came from.</param>
/// <param name="SignatureVerified">Whether the signature verified.</param>
/// <param name="Attempts">How many times it was read again.</param>
/// <param name="CreatedAt">When it was received.</param>
/// <param name="UpdatedAt">When it last changed.</param>
public sealed record SdiInboundLogDto(
    Guid Id,
    Guid? TenantId,
    Guid? InvoiceId,
    string Provider,
    string EventType,
    string? SdiUuid,
    string Fingerprint,
    IReadOnlyDictionary<string, JsonElement>? Payload,
    string Status,
    string? Error,
    DateTime? ProcessedAt,
    string? SourceReference,
    bool? SignatureVerified,
    int Attempts,
    DateTime? CreatedAt,
    DateTime? UpdatedAt);
