// <copyright file="ListRecordCommentsQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Grid;
using MediatR;

namespace FatturaFacile.Application.Collaboration;

/// <summary>The comments of a record, newest first.</summary>
/// <param name="RecordType">The record type key.</param>
/// <param name="RecordId">The record.</param>
/// <param name="Grid">The grid request.</param>
public sealed record ListRecordCommentsQuery(string RecordType, Guid RecordId, GridRequest Grid) : IRequest<GridResult<CollabCommentDto>>;
