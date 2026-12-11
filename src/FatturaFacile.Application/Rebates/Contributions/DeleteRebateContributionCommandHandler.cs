// <copyright file="DeleteRebateContributionCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Rebates.Common;
using FatturaFacile.Domain.Rebates;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Rebates.Contributions;

/// <summary>
/// Handles <see cref="DeleteRebateContributionCommand"/> (Laravel "RebateContributionService::remove").
/// </summary>
/// <param name="contributions">The contributions.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class DeleteRebateContributionCommandHandler(IRepository<RebateContribution> contributions, IUnitOfWork unitOfWork)
    : IRequestHandler<DeleteRebateContributionCommand, Unit>
{
    /// <inheritdoc/>
    public Task<Unit> Handle(DeleteRebateContributionCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<Unit> HandleCoreAsync(DeleteRebateContributionCommand command, CancellationToken cancellationToken)
    {
        var contribution = await contributions.GetByIdAsync(command.ContributionId, cancellationToken).ConfigureAwait(false)
            ?? throw RebateErrors.ContributionNotFound();
        if (!contribution.IsPlanned)
        {
            throw RebateErrors.ContributionLocked();
        }

        contributions.Remove(contribution);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return Unit.Value;
    }
}
