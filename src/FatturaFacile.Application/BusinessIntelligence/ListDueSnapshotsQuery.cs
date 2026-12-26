// <copyright file="ListDueSnapshotsQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.BusinessIntelligence;

/// <summary>The saved queries of the company whose snapshot is due.</summary>
public sealed record ListDueSnapshotsQuery : IQuery<IReadOnlyList<Guid>>;
