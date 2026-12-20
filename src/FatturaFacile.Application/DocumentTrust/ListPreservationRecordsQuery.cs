// <copyright file="ListPreservationRecordsQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Grid;
using MediatR;

namespace FatturaFacile.Application.DocumentTrust;

/// <summary>Lists the preservation records of a document, newest first.</summary>
/// <param name="Grid">The grid request.</param>
/// <param name="DocumentId">The document.</param>
public sealed record ListPreservationRecordsQuery(GridRequest Grid, Guid? DocumentId) : IRequest<GridResult<PreservationRecordDto>>;
