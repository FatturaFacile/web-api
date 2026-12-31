// <copyright file="GetBiDatasetQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.BusinessIntelligence;

/// <summary>Describes one dataset.</summary>
/// <param name="Key">The dataset key.</param>
public sealed record GetBiDatasetQuery(string Key) : IQuery<BiDatasetDto>;
