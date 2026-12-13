// <copyright file="SedaMessageDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Diagnostics.CodeAnalysis;

namespace FatturaFacile.Application.Treasury.Seda;

/// <summary>A SEDA message.</summary>
/// <param name="Id">The message.</param>
/// <param name="MandateId">The mandate.</param>
/// <param name="Direction">outbound or inbound.</param>
/// <param name="MessageType">The kind.</param>
/// <param name="Status">The status.</param>
/// <param name="Reference">The reference.</param>
/// <param name="ResponseCode">The reason code.</param>
/// <param name="ProcessedAt">When it was answered.</param>
/// <param name="CreatedAt">When it was created.</param>
[SuppressMessage("Major Code Smell", "S107:Methods should not have too many parameters", Justification = "The fields of the resource.")]
public sealed record SedaMessageDto(
    Guid Id,
    Guid MandateId,
    string Direction,
    string MessageType,
    string Status,
    string Reference,
    string? ResponseCode,
    DateTime? ProcessedAt,
    DateTime? CreatedAt);
