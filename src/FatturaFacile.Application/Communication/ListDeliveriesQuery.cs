// <copyright file="ListDeliveriesQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Grid;
using MediatR;

namespace FatturaFacile.Application.Communication;

/// <summary>Lists the delivery log, newest first.</summary>
/// <param name="Grid">The grid part.</param>
/// <param name="DocumentId">Only of this document.</param>
/// <param name="Channel">Only of this channel.</param>
/// <param name="Status">Only with this outcome.</param>
/// <param name="MessageType">Only of this kind.</param>
/// <param name="From">From this day (yyyy-MM-dd).</param>
/// <param name="To">To this day (yyyy-MM-dd).</param>
public sealed record ListDeliveriesQuery(GridRequest Grid, Guid? DocumentId, string? Channel, string? Status, string? MessageType, string? From, string? To)
    : IRequest<GridResult<DeliveryLogDto>>
{
    /// <summary>Gets the type of the documents to list, or <see langword="null"/> for all.</summary>
    public string? DocumentType { get; init; }
}
