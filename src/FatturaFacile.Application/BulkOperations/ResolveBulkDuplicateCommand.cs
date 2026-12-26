// <copyright file="ResolveBulkDuplicateCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;
using MediatR;

namespace FatturaFacile.Application.BulkOperations;

/// <summary>Merges, keeps or drops a parked row.</summary>
/// <param name="Id">The operation.</param>
/// <param name="ReviewId">The review.</param>
/// <param name="Action">"merge", "keep_both" or "dismiss".</param>
public sealed record ResolveBulkDuplicateCommand(Guid Id, Guid ReviewId, string? Action) : IRequest<BulkDuplicateReviewDto>, ITransactionalRequest;
