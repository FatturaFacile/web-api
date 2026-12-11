// <copyright file="CreateRebateAgreementCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.Rebates.Common;
using FatturaFacile.Domain.Rebates;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Rebates.Agreements;

/// <summary>
/// Handles <see cref="CreateRebateAgreementCommand"/> (Laravel "AgreementController::store"): saves the draft agreement and its scale of
/// tiers in one transaction.
/// </summary>
/// <param name="agreements">The agreements.</param>
/// <param name="tierSync">The tier writer.</param>
/// <param name="reader">The agreement presenter.</param>
/// <param name="tenants">The active company.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class CreateRebateAgreementCommandHandler(
    IRepository<RebateAgreement> agreements,
    RebateTierSync tierSync,
    RebateAgreementReader reader,
    ITenantProvider tenants,
    IUnitOfWork unitOfWork) : IRequestHandler<CreateRebateAgreementCommand, RebateAgreementDto>
{
    /// <inheritdoc/>
    public Task<RebateAgreementDto> Handle(CreateRebateAgreementCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<RebateAgreementDto> HandleCoreAsync(CreateRebateAgreementCommand command, CancellationToken cancellationToken)
    {
        var agreement = new RebateAgreement(command.Code.Value!, command.Name.Value!, new RebateAgreementTerms
        {
            Direction = command.Direction.Value!,
            ContactId = command.ContactId.Value!.Value,
            TierMode = command.TierMode.Value ?? RebateTierModes.Retroactive,
            StartsOn = command.StartsOn.Value!.Value,
            EndsOn = command.EndsOn.Value!.Value,
            Currency = command.Currency.Value ?? "EUR",
            Notes = command.Notes.Value,
            RebateType = command.RebateType.Value ?? RebateTypes.TieredVolume,
            SupplierContractId = command.SupplierContractId.Value,
            FixedBonusTarget = command.FixedBonusTarget.Value,
            FixedBonusAmount = command.FixedBonusAmount.Value,
            AccrualFrequency = command.AccrualFrequency.Value ?? RebateAccrualFrequencies.Monthly,
            AccrualAccountId = command.AccrualAccountId.Value,
            IncomeAccountId = command.IncomeAccountId.Value,
        });
        agreement.AssignTenant(tenants.TenantId);
        await agreements.AddAsync(agreement, cancellationToken).ConfigureAwait(false);
        await tierSync.ReplaceAsync(agreement.Id, command.Tiers.Value ?? [], cancellationToken).ConfigureAwait(false);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return (await reader.PresentAsync([agreement], withContributions: false, cancellationToken).ConfigureAwait(false))[0];
    }
}
