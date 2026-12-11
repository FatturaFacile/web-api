// <copyright file="CreateRebateContributionCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.Rebates.Common;
using FatturaFacile.Domain.Rebates;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Rebates.Contributions;

/// <summary>
/// Handles <see cref="CreateRebateContributionCommand"/> (Laravel "RebateContributionService::add").
/// </summary>
/// <param name="agreements">The agreements.</param>
/// <param name="contributions">The contributions.</param>
/// <param name="tenants">The active company.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class CreateRebateContributionCommandHandler(
    IRepository<RebateAgreement> agreements,
    IRepository<RebateContribution> contributions,
    ITenantProvider tenants,
    IUnitOfWork unitOfWork) : IRequestHandler<CreateRebateContributionCommand, RebateContributionDto>
{
    /// <inheritdoc/>
    public Task<RebateContributionDto> Handle(CreateRebateContributionCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<RebateContributionDto> HandleCoreAsync(CreateRebateContributionCommand command, CancellationToken cancellationToken)
    {
        var agreement = await agreements.GetByIdAsync(command.AgreementId, cancellationToken).ConfigureAwait(false)
            ?? throw RebateErrors.AgreementNotFound();
        if (agreement.Status is not (RebateAgreementStatuses.Draft or RebateAgreementStatuses.Active))
        {
            throw RebateErrors.ContributionAgreementClosed();
        }

        var contribution = new RebateContribution(agreement.Id, command.Kind.Value!, command.Description.Value!, command.Amount.Value!.Value, command.DueOn.Value!.Value);
        contribution.AssignTenant(tenants.TenantId);
        await contributions.AddAsync(contribution, cancellationToken).ConfigureAwait(false);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return RebateAgreementReader.Present(contribution);
    }
}
