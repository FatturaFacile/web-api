// <copyright file="DeleteRebateAgreementCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Rebates.Common;
using FatturaFacile.Domain.Rebates;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Rebates.Agreements;

/// <summary>
/// Handles <see cref="DeleteRebateAgreementCommand"/> (Laravel "RebateAgreementService::delete"): only a draft can be deleted.
/// </summary>
/// <param name="agreements">The agreements.</param>
/// <param name="tiers">The tiers.</param>
/// <param name="contributions">The contributions.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class DeleteRebateAgreementCommandHandler(
    IRepository<RebateAgreement> agreements,
    IRepository<RebateTier> tiers,
    IRepository<RebateContribution> contributions,
    IUnitOfWork unitOfWork) : IRequestHandler<DeleteRebateAgreementCommand, Unit>
{
    /// <inheritdoc/>
    public Task<Unit> Handle(DeleteRebateAgreementCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<Unit> HandleCoreAsync(DeleteRebateAgreementCommand command, CancellationToken cancellationToken)
    {
        var agreement = await agreements.GetByIdAsync(command.AgreementId, cancellationToken).ConfigureAwait(false)
            ?? throw RebateErrors.AgreementNotFound();
        if (!agreement.IsDraft)
        {
            throw RebateErrors.AgreementDeleteDraftOnly();
        }

        foreach (var tier in await tiers.ListAsync(t => t.AgreementId == agreement.Id, cancellationToken).ConfigureAwait(false))
        {
            tiers.Remove(tier);
        }

        foreach (var contribution in await contributions.ListAsync(c => c.AgreementId == agreement.Id, cancellationToken).ConfigureAwait(false))
        {
            contributions.Remove(contribution);
        }

        agreements.Remove(agreement);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return Unit.Value;
    }
}
