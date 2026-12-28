// <copyright file="GetExtractionBatchQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Beekeeping;

/// <summary>
/// One extraction batch with its intakes and jarring runs.
/// </summary>
/// <param name="Id">The batch.</param>
public sealed record GetExtractionBatchQuery(Guid Id) : IQuery<ExtractionBatchDto>;
