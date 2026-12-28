// <copyright file="ListTagRecordsQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.Collaboration;

/// <summary>The records that carry a tag, limited to the types the member may read.</summary>
/// <param name="TagId">The tag.</param>
/// <param name="Type">Only this record type.</param>
public sealed record ListTagRecordsQuery(Guid TagId, string? Type) : IRequest<IReadOnlyList<CollaborationSearchHitDto>>;
