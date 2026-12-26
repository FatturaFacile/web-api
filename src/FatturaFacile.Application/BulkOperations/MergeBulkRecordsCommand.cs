// <copyright file="MergeBulkRecordsCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;
using MediatR;

namespace FatturaFacile.Application.BulkOperations;

/// <summary>Merges duplicate records into a survivor.</summary>
/// <param name="Input">The request.</param>
public sealed record MergeBulkRecordsCommand(BulkMergeInput Input) : IRequest<BulkMergeResult>, ITransactionalRequest;
