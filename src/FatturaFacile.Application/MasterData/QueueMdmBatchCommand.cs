// <copyright file="QueueMdmBatchCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.MasterData;

/// <summary>Queues the enrichment and the duplicate scan of every partner.</summary>
/// <param name="Enrich">Whether to enrich; true when omitted.</param>
/// <param name="ScanDuplicates">Whether to scan; true when omitted.</param>
public sealed record QueueMdmBatchCommand(bool? Enrich = null, bool? ScanDuplicates = null) : IRequest<BatchResultDto>;
