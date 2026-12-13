// <copyright file="SettleSddBatchCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Treasury.SddCollections;

/// <summary>Books the credit of a submitted batch.</summary>
/// <param name="Id">The batch.</param>
/// <param name="ValueDate">The value date (the collection date by default).</param>
public sealed record SettleSddBatchCommand(Guid Id, Optional<DateOnly?> ValueDate) : ICommand<SddCollectionBatchDto>, ITransactionalRequest;
