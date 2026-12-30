// <copyright file="ListSemanticDatasetsQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Analytics.Semantic;

/// <summary>The datasets the caller may read.</summary>
public sealed record ListSemanticDatasetsQuery : IQuery<IReadOnlyList<SemanticDatasetDto>>;
