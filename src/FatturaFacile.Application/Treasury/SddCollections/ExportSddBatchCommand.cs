// <copyright file="ExportSddBatchCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Treasury.SddCollections;

/// <summary>Builds the pain.008 file of a batch.</summary>
/// <param name="Id">The batch.</param>
public sealed record ExportSddBatchCommand(Guid Id) : ICommand<SddCollectionBatchDto>, ITransactionalRequest;
