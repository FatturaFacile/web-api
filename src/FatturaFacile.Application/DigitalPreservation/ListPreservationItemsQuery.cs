// <copyright file="ListPreservationItemsQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Grid;
using MediatR;

namespace FatturaFacile.Application.DigitalPreservation;

/// <summary>Lists the documents kept in the batches.</summary>
/// <param name="Grid">The page asked for.</param>
/// <param name="BatchId">Narrows the list to one batch.</param>
/// <param name="Search">Narrows the list to the documents whose file name, number or counterpart holds the text.</param>
/// <param name="IpAddress">The address the request came from.</param>
public sealed record ListPreservationItemsQuery(GridRequest Grid, Guid? BatchId, string? Search, string? IpAddress)
    : IRequest<GridResult<PreservationBatchItemDto>>;
