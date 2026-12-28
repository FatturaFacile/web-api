// <copyright file="ListExtractionBatchesQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Beekeeping;

/// <summary>
/// The extraction batches with their jarring runs, latest first.
/// </summary>
public sealed record ListExtractionBatchesQuery : IQuery<IReadOnlyList<ExtractionBatchDto>>;
