// <copyright file="ListRecordTagsQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.Collaboration;

/// <summary>The tags of a record.</summary>
/// <param name="RecordType">The record type key.</param>
/// <param name="RecordId">The record.</param>
public sealed record ListRecordTagsQuery(string RecordType, Guid RecordId) : IRequest<IReadOnlyList<CollabTagDto>>;
