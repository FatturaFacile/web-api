// <copyright file="ListOcrInboxQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Grid;
using MediatR;

namespace FatturaFacile.Application.OcrExtraction;

/// <summary>Lists the jobs of the review inbox, newest first.</summary>
/// <param name="Grid">The grid request.</param>
/// <param name="Status">The state to show; empty shows the jobs that wait for a person.</param>
/// <param name="JobId">Shows only this job.</param>
public sealed record ListOcrInboxQuery(GridRequest Grid, string? Status, Guid? JobId) : IRequest<GridResult<OcrJobDto>>;
