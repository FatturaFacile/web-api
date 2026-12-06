// <copyright file="ResolveInvoiceMatchPartiallyCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Procurement.InvoiceMatching;

/// <summary>
/// Handles <see cref="ResolveInvoiceMatchPartiallyCommand"/>.
/// </summary>
/// <param name="reader">The run reader.</param>
/// <param name="resolver">The resolver.</param>
/// <param name="currentUser">The current user.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class ResolveInvoiceMatchPartiallyCommandHandler(InvoiceMatchReader reader, InvoiceMatchResolver resolver, ICurrentUserService currentUser, IUnitOfWork unitOfWork)
    : IRequestHandler<ResolveInvoiceMatchPartiallyCommand, InvoiceMatchRunDto>
{
    /// <inheritdoc/>
    public Task<InvoiceMatchRunDto> Handle(ResolveInvoiceMatchPartiallyCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<InvoiceMatchRunDto> HandleCoreAsync(ResolveInvoiceMatchPartiallyCommand request, CancellationToken cancellationToken)
    {
        var run = await reader.RequireAsync(request.Id, cancellationToken).ConfigureAwait(false);
        var result = await resolver.ResolvePartiallyAsync(run, [.. (request.LineIds ?? []).Select(Guid.Parse)], new ResolutionRequest(request.Reason, currentUser.UserId), cancellationToken).ConfigureAwait(false);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return await reader.PresentDetailAsync(result, cancellationToken).ConfigureAwait(false);
    }
}
