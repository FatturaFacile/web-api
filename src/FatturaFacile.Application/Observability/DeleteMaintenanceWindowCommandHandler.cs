// <copyright file="DeleteMaintenanceWindowCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.Observability;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Observability;

/// <summary>Handles <see cref="DeleteMaintenanceWindowCommand"/>.</summary>
/// <param name="windows">The windows.</param>
/// <param name="unitOfWork">The unit of work.</param>
/// <param name="cache">The status page cache.</param>
public sealed class DeleteMaintenanceWindowCommandHandler(IRepository<MaintenanceWindow> windows, IUnitOfWork unitOfWork, PublicStatusCache cache)
    : IRequestHandler<DeleteMaintenanceWindowCommand>
{
    /// <inheritdoc/>
    public Task Handle(DeleteMaintenanceWindowCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task HandleCoreAsync(DeleteMaintenanceWindowCommand request, CancellationToken cancellationToken)
    {
        var window = await windows.GetByIdAsync(request.Id, cancellationToken).ConfigureAwait(false)
            ?? throw EntityNotFoundException.For("MaintenanceWindow", request.Id);
        windows.Remove(window);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        cache.Clear();
    }
}
