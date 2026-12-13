// <copyright file="SubmitSddBatchCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Treasury.SddCollections;

/// <summary>Records that the exported file was sent to the bank.</summary>
/// <param name="Id">The batch.</param>
public sealed record SubmitSddBatchCommand(Guid Id) : ICommand<SddCollectionBatchDto>, ITransactionalRequest;
