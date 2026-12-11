// <copyright file="UpdateRebateContributionCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Rebates.Common;
using FatturaFacile.Domain.Rebates;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Rebates.Contributions;

/// <summary>
/// Handles <see cref="UpdateRebateContributionCommand"/> (Laravel "RebateContributionService::update").
/// </summary>
/// <param name="contributions">The contributions.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class UpdateRebateContributionCommandHandler(IRepository<RebateContribution> contributions, IUnitOfWork unitOfWork)
    : IRequestHandler<UpdateRebateContributionCommand, RebateContributionDto>
{
    /// <inheritdoc/>
    public Task<RebateContributionDto> Handle(UpdateRebateContributionCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<RebateContributionDto> HandleCoreAsync(UpdateRebateContributionCommand command, CancellationToken cancellationToken)
    {
        var contribution = await contributions.GetByIdAsync(command.ContributionId, cancellationToken).ConfigureAwait(false)
            ?? throw RebateErrors.ContributionNotFound();
        if (!contribution.IsPlanned)
        {
            throw RebateErrors.ContributionLocked();
        }

        contribution.Change(
            command.Kind.Value ?? contribution.Kind,
            command.Description.Value ?? contribution.Description,
            command.Amount.Value ?? contribution.Amount,
            command.DueOn.Value ?? contribution.DueOn);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return RebateAgreementReader.Present(contribution);
    }
}
