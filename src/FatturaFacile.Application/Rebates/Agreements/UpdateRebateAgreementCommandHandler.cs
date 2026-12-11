// <copyright file="UpdateRebateAgreementCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Rebates.Common;
using FatturaFacile.Domain.Rebates;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Rebates.Agreements;

/// <summary>
/// Handles <see cref="UpdateRebateAgreementCommand"/> (Laravel "RebateAgreementService::update"): the structure of an agreement that is
/// no longer a draft is locked, a stale version is refused and the version is raised by every change.
/// </summary>
/// <param name="agreements">The agreements.</param>
/// <param name="tierSync">The tier writer.</param>
/// <param name="reader">The agreement presenter.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class UpdateRebateAgreementCommandHandler(
    IRepository<RebateAgreement> agreements,
    RebateTierSync tierSync,
    RebateAgreementReader reader,
    IUnitOfWork unitOfWork) : IRequestHandler<UpdateRebateAgreementCommand, RebateAgreementDto>
{
    /// <inheritdoc/>
    public Task<RebateAgreementDto> Handle(UpdateRebateAgreementCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private static bool SendsStructure(UpdateRebateAgreementCommand command) =>
        SendsIdentity(command) || SendsPeriod(command) || SendsProgramme(command);

    private static bool SendsIdentity(UpdateRebateAgreementCommand command) =>
        command.Direction.HasValue || command.ContactId.HasValue || command.SupplierContractId.HasValue;

    private static bool SendsPeriod(UpdateRebateAgreementCommand command) =>
        command.StartsOn.HasValue || command.Currency.HasValue || command.TierMode.HasValue;

    private static bool SendsProgramme(UpdateRebateAgreementCommand command) =>
        command.Tiers.HasValue || command.RebateType.HasValue || command.FixedBonusTarget.HasValue || command.FixedBonusAmount.HasValue;

    private static RebateAgreementTerms Merge(RebateAgreement agreement, UpdateRebateAgreementCommand command) =>
        new()
        {
            Direction = command.Direction.Value ?? agreement.Direction,
            ContactId = command.ContactId.Value ?? agreement.ContactId,
            TierMode = command.TierMode.Value ?? agreement.TierMode,
            StartsOn = command.StartsOn.Value ?? agreement.StartsOn,
            EndsOn = command.EndsOn.Value ?? agreement.EndsOn,
            Currency = command.Currency.Value ?? agreement.Currency,
            Notes = command.Notes.HasValue ? command.Notes.Value : agreement.Notes,
            RebateType = command.RebateType.Value ?? agreement.RebateType,
            SupplierContractId = command.SupplierContractId.HasValue ? command.SupplierContractId.Value : agreement.SupplierContractId,
            FixedBonusTarget = command.FixedBonusTarget.HasValue ? command.FixedBonusTarget.Value : agreement.FixedBonusTarget,
            FixedBonusAmount = command.FixedBonusAmount.HasValue ? command.FixedBonusAmount.Value : agreement.FixedBonusAmount,
            AccrualFrequency = command.AccrualFrequency.Value ?? agreement.AccrualFrequency,
            AccrualAccountId = command.AccrualAccountId.HasValue ? command.AccrualAccountId.Value : agreement.AccrualAccountId,
            IncomeAccountId = command.IncomeAccountId.HasValue ? command.IncomeAccountId.Value : agreement.IncomeAccountId,
        };

    private async Task<RebateAgreementDto> HandleCoreAsync(UpdateRebateAgreementCommand command, CancellationToken cancellationToken)
    {
        var agreement = await agreements.GetByIdAsync(command.AgreementId, cancellationToken).ConfigureAwait(false)
            ?? throw RebateErrors.AgreementNotFound();
        if (!agreement.IsDraft && SendsStructure(command))
        {
            throw RebateErrors.AgreementLocked();
        }

        if (command.Version.Value is { } version && version != agreement.Version)
        {
            throw RebateErrors.AgreementVersionConflict();
        }

        if (command.Code.Value is { } code)
        {
            agreement.Recode(code);
        }

        if (command.Name.Value is { } name)
        {
            agreement.Rename(name);
        }

        var terms = Merge(agreement, command);
        if (terms.EndsOn < terms.StartsOn)
        {
            throw RebateErrors.AgreementPeriod();
        }

        agreement.Redefine(terms);
        agreement.BumpVersion();
        if (command.Tiers.Value is { } scale)
        {
            await tierSync.ReplaceAsync(agreement.Id, scale, cancellationToken).ConfigureAwait(false);
        }

        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return (await reader.PresentAsync([agreement], withContributions: false, cancellationToken).ConfigureAwait(false))[0];
    }
}
