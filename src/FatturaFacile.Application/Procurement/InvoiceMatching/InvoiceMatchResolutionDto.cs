// <copyright file="InvoiceMatchResolutionDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json.Serialization;
using FatturaFacile.Application.Responses;

namespace FatturaFacile.Application.Procurement.InvoiceMatching;

/// <summary>
/// An action taken on a blocked invoice (Laravel "InvoiceMatchResolutionResource").
/// </summary>
/// <param name="Id">The resolution.</param>
/// <param name="RunId">The matching run.</param>
/// <param name="Action">The action.</param>
/// <param name="FromStatus">The status before.</param>
/// <param name="ToStatus">The status after.</param>
/// <param name="Reason">The reason given.</param>
/// <param name="ActorId">Who took the action.</param>
/// <param name="ActorName">The name of the user.</param>
/// <param name="Context">The context of the action.</param>
/// <param name="ResolvedAt">When.</param>
public sealed record InvoiceMatchResolutionDto(
    Guid Id,
    Guid RunId,
    string Action,
    string? FromStatus,
    string? ToStatus,
    string? Reason,
    Guid? ActorId,
    string? ActorName,
    [property: JsonConverter(typeof(RawJsonStringConverter))] string? Context,
    DateTime ResolvedAt);
