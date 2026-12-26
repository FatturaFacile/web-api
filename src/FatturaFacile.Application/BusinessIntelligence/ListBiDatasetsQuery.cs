// <copyright file="ListBiDatasetsQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.BusinessIntelligence;

/// <summary>Lists the datasets of the explorer.</summary>
public sealed record ListBiDatasetsQuery : IQuery<IReadOnlyList<BiDatasetDto>>;
