// <copyright file="SyncArubaCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.ArubaEInvoicing;

/// <summary>Handles <see cref="SyncArubaCommand"/>: Aruba is read now, in the request, because the host has no background queue.</summary>
/// <param name="synchronizer">Aligns the company with Aruba.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class SyncArubaCommandHandler(ArubaInvoiceSynchronizer synchronizer, IUnitOfWork unitOfWork)
    : IRequestHandler<SyncArubaCommand, ArubaSyncResultDto>
{
    /// <inheritdoc/>
    public Task<ArubaSyncResultDto> Handle(SyncArubaCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(cancellationToken);
    }

    private async Task<ArubaSyncResultDto> HandleCoreAsync(CancellationToken cancellationToken)
    {
        var result = await synchronizer.SyncAsync(cancellationToken).ConfigureAwait(false);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return result;
    }
}
