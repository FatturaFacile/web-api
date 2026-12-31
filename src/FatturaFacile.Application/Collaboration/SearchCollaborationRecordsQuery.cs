// <copyright file="SearchCollaborationRecordsQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.Collaboration;

/// <summary>Searches the records the member may read for a text.</summary>
/// <param name="Term">The text, 2 to 100 characters.</param>
/// <param name="Types">Only these record type keys.</param>
/// <param name="Limit">Hits per type, 1 to 10, default 5.</param>
public sealed record SearchCollaborationRecordsQuery(string? Term, IReadOnlyList<string>? Types, int? Limit) : IRequest<IReadOnlyList<CollaborationSearchHitDto>>;
