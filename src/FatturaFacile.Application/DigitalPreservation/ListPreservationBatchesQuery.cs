// <copyright file="ListPreservationBatchesQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Grid;
using MediatR;

namespace FatturaFacile.Application.DigitalPreservation;

/// <summary>Lists the digital preservation batches, newest first.</summary>
/// <param name="Grid">The grid request.</param>
/// <param name="Status">Only this state.</param>
/// <param name="Jurisdiction">Only this regime.</param>
/// <param name="DocumentCategory">Only this class of documents.</param>
/// <param name="Search">Only the batches whose number contains this text.</param>
public sealed record ListPreservationBatchesQuery(GridRequest Grid, string? Status, string? Jurisdiction, string? DocumentCategory, string? Search)
    : IRequest<GridResult<PreservationBatchDto>>;
