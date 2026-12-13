// <copyright file="DownloadSddBatchQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Treasury.SddCollections;

/// <summary>Downloads the pain.008 file of a batch.</summary>
/// <param name="Id">The batch.</param>
public sealed record DownloadSddBatchQuery(Guid Id) : IQuery<SddBatchFileDto>;
