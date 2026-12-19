// <copyright file="UpdateStorageQuotaCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.DocumentManagement;

/// <summary>Handles <see cref="UpdateStorageQuotaCommand"/>.</summary>
/// <param name="quota">The quota.</param>
/// <param name="access">Who may do what.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class UpdateStorageQuotaCommandHandler(DmsQuota quota, DmsAccess access, IUnitOfWork unitOfWork)
    : IRequestHandler<UpdateStorageQuotaCommand, DmsStorageUsageDto>
{
    /// <inheritdoc/>
    public Task<DmsStorageUsageDto> Handle(UpdateStorageQuotaCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<DmsStorageUsageDto> HandleCoreAsync(UpdateStorageQuotaCommand request, CancellationToken cancellationToken)
    {
        _ = await access.RequireManagerAsync(cancellationToken).ConfigureAwait(false);
        await quota.SetAsync(request.QuotaBytes.Value is { } bytes ? (long)bytes : null, cancellationToken).ConfigureAwait(false);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return await quota.UsageAsync(cancellationToken).ConfigureAwait(false);
    }
}
