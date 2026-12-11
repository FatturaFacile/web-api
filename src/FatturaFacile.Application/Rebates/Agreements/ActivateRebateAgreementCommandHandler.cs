// <copyright file="ActivateRebateAgreementCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Rebates.Common;
using FatturaFacile.Domain.Rebates;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Rebates.Agreements;

/// <summary>
/// Handles <see cref="ActivateRebateAgreementCommand"/> (Laravel "RebateAgreementService::activate").
/// </summary>
/// <param name="agreements">The agreements.</param>
/// <param name="tiers">The tiers.</param>
/// <param name="contributions">The contributions.</param>
/// <param name="reader">The agreement presenter.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class ActivateRebateAgreementCommandHandler(
    IRepository<RebateAgreement> agreements,
    IRepository<RebateTier> tiers,
    IRepository<RebateContribution> contributions,
    RebateAgreementReader reader,
    IUnitOfWork unitOfWork) : IRequestHandler<ActivateRebateAgreementCommand, RebateAgreementDto>
{
    /// <inheritdoc/>
    public Task<RebateAgreementDto> Handle(ActivateRebateAgreementCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<RebateAgreementDto> HandleCoreAsync(ActivateRebateAgreementCommand command, CancellationToken cancellationToken)
    {
        var agreement = await agreements.GetByIdAsync(command.AgreementId, cancellationToken).ConfigureAwait(false)
            ?? throw RebateErrors.AgreementNotFound();
        if (!agreement.IsDraft)
        {
            throw RebateErrors.AgreementNotDraft();
        }

        if (string.Equals(agreement.RebateType, RebateTypes.TieredVolume, StringComparison.Ordinal) && !await tiers.AnyAsync(t => t.AgreementId == agreement.Id, cancellationToken).ConfigureAwait(false))
        {
            throw RebateErrors.AgreementTiersRequired();
        }

        if (string.Equals(agreement.RebateType, RebateTypes.FixedBonus, StringComparison.Ordinal) && (agreement.FixedBonusTarget is null || agreement.FixedBonusAmount is null))
        {
            throw RebateErrors.AgreementBonusRequired();
        }

        if (string.Equals(agreement.RebateType, RebateTypes.MarketingContribution, StringComparison.Ordinal) && !await contributions.AnyAsync(c => c.AgreementId == agreement.Id, cancellationToken).ConfigureAwait(false))
        {
            throw RebateErrors.AgreementContributionsRequired();
        }

        agreement.Activate();
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return (await reader.PresentAsync([agreement], withContributions: false, cancellationToken).ConfigureAwait(false))[0];
    }
}
