// <copyright file="SaveBudgetActualVolumeCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using AutoMapper;
using FatturaFacile.Application.Budgeting.Common;
using FatturaFacile.Application.Budgeting.Lines;
using FatturaFacile.Domain.Budgeting;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Budgeting.Actuals;

/// <summary>Handles <see cref="SaveBudgetActualVolumeCommand"/>.</summary>
/// <param name="access">The access rule.</param>
/// <param name="store">The dimension checks.</param>
/// <param name="volumes">The volumes.</param>
/// <param name="unitOfWork">The unit of work.</param>
/// <param name="mapper">The mapper.</param>
public sealed class SaveBudgetActualVolumeCommandHandler(
    BudgetControlAccess access,
    BudgetLineStore store,
    IRepository<BudgetActualVolume> volumes,
    IUnitOfWork unitOfWork,
    IMapper mapper) : IRequestHandler<SaveBudgetActualVolumeCommand, BudgetActualVolumeDto>
{
    /// <inheritdoc/>
    public Task<BudgetActualVolumeDto> Handle(SaveBudgetActualVolumeCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<BudgetActualVolumeDto> HandleCoreAsync(SaveBudgetActualVolumeCommand request, CancellationToken cancellationToken)
    {
        await access.EnsureCanManageAsync(cancellationToken).ConfigureAwait(false);
        var accountId = request.AccountId.Value!.Value;
        var costCenterId = request.CostCenterId.Value;
        var projectId = request.ProjectId.Value;
        await store.EnsureDimensionsAsync(new BudgetLineKey(accountId, costCenterId, projectId), cancellationToken).ConfigureAwait(false);
        var month = request.Month.Value!;
        var found = await volumes
            .ListAsync(v => v.AccountId == accountId && v.Month == month && v.CostCenterId == costCenterId && v.ProjectId == projectId, cancellationToken)
            .ConfigureAwait(false);
        var volume = found.Count > 0 ? found[0] : new BudgetActualVolume { AccountId = accountId, CostCenterId = costCenterId, ProjectId = projectId, Month = month };
        volume.Quantity = BudgetNumbers.Round(request.Quantity.Value!.Value, 3);
        volume.Notes = request.Notes.Value;
        if (found.Count > 0)
        {
            volumes.Update(volume);
        }
        else
        {
            await volumes.AddAsync(volume, cancellationToken).ConfigureAwait(false);
        }

        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return mapper.Map<BudgetActualVolumeDto>(volume);
    }
}
