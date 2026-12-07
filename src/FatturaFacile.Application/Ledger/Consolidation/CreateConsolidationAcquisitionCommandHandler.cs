// <copyright file="CreateConsolidationAcquisitionCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Ledger;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Ledger.Consolidation;

/// <summary>
/// Handles <see cref="CreateConsolidationAcquisitionCommand"/>: the acquisition is returned with the adjustments that were sent.
/// </summary>
/// <param name="groups">The group store.</param>
/// <param name="acquisitions">The acquisition repository.</param>
/// <param name="adjustments">The fair value adjustment repository.</param>
/// <param name="store">The acquisition store.</param>
/// <param name="unitOfWork">The unit of work, saved before the acquisition is read back.</param>
public sealed class CreateConsolidationAcquisitionCommandHandler(
    ConsolidationGroupStore groups,
    IRepository<ConsolidationAcquisition> acquisitions,
    IRepository<ConsolidationFairValueAdjustment> adjustments,
    ConsolidationAcquisitionStore store,
    IUnitOfWork unitOfWork)
    : IRequestHandler<CreateConsolidationAcquisitionCommand, ConsolidationAcquisitionDto>
{
    /// <inheritdoc/>
    public Task<ConsolidationAcquisitionDto> Handle(CreateConsolidationAcquisitionCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<ConsolidationAcquisitionDto> HandleCoreAsync(CreateConsolidationAcquisitionCommand command, CancellationToken cancellationToken)
    {
        var group = await groups.GetAsync(command.GroupId, cancellationToken).ConfigureAwait(false);
        var acquisition = new ConsolidationAcquisition(group.Id, command.MemberTenantId!.Value, command.AcquisitionDate!.Value, command.NetAssetsAtAcquisition!.Value);
        acquisition.Describe(command.Cost, command.AcquiredPercentage, command.InputCurrency, command.ExpectedFutureCharges, command.ProvisionReleaseYears);
        acquisition.SetDeferredTax(command.RecogniseDeferredTax ?? false, command.DeferredTaxRate);
        await acquisitions.AddAsync(acquisition, cancellationToken).ConfigureAwait(false);
        foreach (var input in command.FairValueAdjustments ?? [])
        {
            var adjustment = new ConsolidationFairValueAdjustment(acquisition.Id, input.AccountCode!, input.AccountName, input.AccountType!, input.Amount!.Value, input.UsefulLifeYears);
            await adjustments.AddAsync(adjustment, cancellationToken).ConfigureAwait(false);
        }

        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return await store.PresentAsync(acquisition, cancellationToken).ConfigureAwait(false);
    }
}
