// <copyright file="GetSemanticDatasetQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Analytics.Semantic;

/// <summary>One dataset.</summary>
/// <param name="Dataset">The key.</param>
public sealed record GetSemanticDatasetQuery(string Dataset) : IQuery<SemanticDatasetDto>;
