// <copyright file="CrmTimelineEventDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Crm.Customers;

/// <summary>One thing that happened with a customer.</summary>
/// <param name="Type">The kind of record.</param>
/// <param name="Id">The record.</param>
/// <param name="OccurredAt">When.</param>
/// <param name="Title">The title.</param>
/// <param name="Status">The state.</param>
/// <param name="Amount">The amount.</param>
/// <param name="Reference">The number of the record.</param>
/// <param name="Label">The translated kind.</param>
public sealed record CrmTimelineEventDto(
    string Type,
    Guid Id,
    DateTime OccurredAt,
    string Title,
    string? Status,
    string? Amount,
    string? Reference,
    string Label);
