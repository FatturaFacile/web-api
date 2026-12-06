// <copyright file="RunInvoiceMatchBatchCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using MediatR;

namespace FatturaFacile.Application.Procurement.InvoiceMatching;

/// <summary>
/// Handles <see cref="RunInvoiceMatchBatchCommand"/>.
/// </summary>
/// <param name="batch">The batch runner.</param>
/// <param name="currentUser">The current user.</param>
public sealed class RunInvoiceMatchBatchCommandHandler(InvoiceMatchBatchRunner batch, ICurrentUserService currentUser)
    : IRequestHandler<RunInvoiceMatchBatchCommand, InvoiceMatchBatchSummary>
{
    /// <inheritdoc/>
    public Task<InvoiceMatchBatchSummary> Handle(RunInvoiceMatchBatchCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return batch.RunAsync(request.SupplierId, request.Limit ?? InvoiceMatchBatchRunner.DefaultLimit, request.IncludeUnreferenced ?? false, currentUser.UserId, cancellationToken);
    }
}
