// <copyright file="RunInvoiceMatchCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Domain.Procurement;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Procurement.InvoiceMatching;

/// <summary>
/// Handles <see cref="RunInvoiceMatchCommand"/>.
/// </summary>
/// <param name="runner">The runner of one invoice.</param>
/// <param name="reader">The run reader.</param>
/// <param name="currentUser">The current user.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class RunInvoiceMatchCommandHandler(InvoiceMatchRunner runner, InvoiceMatchReader reader, ICurrentUserService currentUser, IUnitOfWork unitOfWork)
    : IRequestHandler<RunInvoiceMatchCommand, InvoiceMatchRunDto>
{
    /// <inheritdoc/>
    public Task<InvoiceMatchRunDto> Handle(RunInvoiceMatchCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<InvoiceMatchRunDto> HandleCoreAsync(RunInvoiceMatchCommand request, CancellationToken cancellationToken)
    {
        var run = await runner.RunAsync(request.PassiveInvoiceId!.Value, request.PurchaseOrderId, MatchTriggers.Manual, currentUser.UserId, cancellationToken).ConfigureAwait(false);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return await reader.PresentDetailAsync(run, cancellationToken).ConfigureAwait(false);
    }
}
