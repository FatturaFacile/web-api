// <copyright file="DeleteCenterCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.AnalyticalAccounting.Common;
using FatturaFacile.Domain.AnalyticalAccounting;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.AnalyticalAccounting.Centers;

/// <summary>Handles <see cref="DeleteCenterCommand"/>.</summary>
/// <param name="centers">The centers.</param>
/// <param name="usage">The references to centers.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class DeleteCenterCommandHandler(IRepository<AnalyticalCenter> centers, CenterUsage usage, IUnitOfWork unitOfWork)
    : IRequestHandler<DeleteCenterCommand, bool>
{
    /// <inheritdoc/>
    public Task<bool> Handle(DeleteCenterCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<bool> HandleCoreAsync(DeleteCenterCommand request, CancellationToken cancellationToken)
    {
        var center = await centers.GetByIdAsync(request.Id, cancellationToken).ConfigureAwait(false) ?? throw AnalyticalErrors.CenterNotFound();
        if (await centers.AnyAsync(c => c.ParentId == center.Id, cancellationToken).ConfigureAwait(false))
        {
            throw AnalyticalErrors.HasChildren();
        }

        if (await usage.IsUsedAsync(center.Id, cancellationToken).ConfigureAwait(false))
        {
            throw AnalyticalErrors.InUse();
        }

        centers.Remove(center);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return true;
    }
}
