// <copyright file="ListRecordActivityQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Grid;
using MediatR;

namespace FatturaFacile.Application.Collaboration;

/// <summary>What happened to a record according to the audit ledger, newest first.</summary>
/// <param name="RecordType">The record type key.</param>
/// <param name="RecordId">The record.</param>
/// <param name="Grid">The grid request.</param>
public sealed record ListRecordActivityQuery(string RecordType, Guid RecordId, GridRequest Grid) : IRequest<GridResult<CollaborationActivityDto>>;
