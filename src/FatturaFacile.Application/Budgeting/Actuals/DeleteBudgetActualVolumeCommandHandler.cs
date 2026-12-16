// <copyright file="DeleteBudgetActualVolumeCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Budgeting.Common;
using FatturaFacile.Domain.Budgeting;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Budgeting.Actuals;

/// <summary>Handles <see cref="DeleteBudgetActualVolumeCommand"/>.</summary>
/// <param name="access">The access rule.</param>
/// <param name="volumes">The volumes.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class DeleteBudgetActualVolumeCommandHandler(BudgetControlAccess access, IRepository<BudgetActualVolume> volumes, IUnitOfWork unitOfWork)
    : IRequestHandler<DeleteBudgetActualVolumeCommand, bool>
{
    /// <inheritdoc/>
    public Task<bool> Handle(DeleteBudgetActualVolumeCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<bool> HandleCoreAsync(DeleteBudgetActualVolumeCommand request, CancellationToken cancellationToken)
    {
        var volume = await volumes.GetByIdAsync(request.Id, cancellationToken).ConfigureAwait(false) ?? throw BudgetErrors.ActualVolumeNotFound();
        await access.EnsureCanManageAsync(cancellationToken).ConfigureAwait(false);
        volumes.Remove(volume);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return true;
    }
}
