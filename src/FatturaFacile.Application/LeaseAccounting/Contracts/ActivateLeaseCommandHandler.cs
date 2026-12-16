// <copyright file="ActivateLeaseCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using AutoMapper;
using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.LeaseAccounting.Common;
using FatturaFacile.Application.LeaseAccounting.Measurement;
using FatturaFacile.Application.LeaseAccounting.Posting;
using FatturaFacile.Domain.LeaseAccounting;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.LeaseAccounting.Contracts;

/// <summary>Handles <see cref="ActivateLeaseCommand"/>. A lease with an exemption becomes active without a schedule.</summary>
/// <param name="access">The posting permission.</param>
/// <param name="contracts">The leases.</param>
/// <param name="versions">The versions.</param>
/// <param name="lines">The schedule rows.</param>
/// <param name="ledger">The ledger poster.</param>
/// <param name="actor">The current user.</param>
/// <param name="clock">The clock.</param>
/// <param name="unitOfWork">The unit of work.</param>
/// <param name="mapper">The mapper.</param>
public sealed class ActivateLeaseCommandHandler(
    LeaseAccess access,
    IRepository<LeaseContract> contracts,
    IRepository<LeaseScheduleVersion> versions,
    IRepository<LeaseScheduleLine> lines,
    LeaseLedgerPoster ledger,
    ICurrentUserService actor,
    IDateTimeProvider clock,
    IUnitOfWork unitOfWork,
    IMapper mapper)
    : IRequestHandler<ActivateLeaseCommand, LeaseContractDto>
{
    /// <inheritdoc/>
    public Task<LeaseContractDto> Handle(ActivateLeaseCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<LeaseContractDto> HandleCoreAsync(ActivateLeaseCommand request, CancellationToken cancellationToken)
    {
        await access.EnsureCanPostAsync(cancellationToken).ConfigureAwait(false);
        var contract = await contracts.GetByIdAsync(request.Id, cancellationToken).ConfigureAwait(false) ?? throw LeaseErrors.ContractNotFound();
        if (!string.Equals(contract.Status, LeaseCatalog.Draft, StringComparison.Ordinal))
        {
            throw LeaseErrors.Transition(contract.Status, LeaseCatalog.Active);
        }

        LeaseScheduleVersion? version = null;
        if (!LeaseMeasurer.IsExempt(contract))
        {
            version = await MeasureAsync(contract, request.PostRecognition.Value ?? true, cancellationToken).ConfigureAwait(false);
            contract.CurrentVersionNumber = version.VersionNumber;
        }

        contract.Status = LeaseCatalog.Active;
        contract.ActivatedAt = clock.UtcNow;
        contract.ActivatedBy = actor.UserId;
        contracts.Update(contract);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        IReadOnlyList<LeaseVersionDto> written = version is null ? [] : [mapper.Map<LeaseVersionDto>(version)];
        return mapper.Map<LeaseContractDto>(contract) with { Versions = written };
    }

    private async Task<LeaseScheduleVersion> MeasureAsync(LeaseContract contract, bool postRecognition, CancellationToken cancellationToken)
    {
        var measured = LeaseMeasurer.Initial(contract);
        var version = new LeaseScheduleVersion
        {
            LeaseContractId = contract.Id,
            VersionNumber = 1,
            EffectiveDate = contract.CommencementDate,
            StartPeriodNumber = 1,
            EndPeriodNumber = measured.EndPeriodNumber,
            DiscountRatePercent = measured.DiscountRatePercent,
            PaymentAmount = measured.PaymentAmount,
            LiabilityAfter = measured.Liability,
            RouAfter = measured.RightOfUse,
            LiabilityAdjustment = measured.Liability,
            RouAdjustment = measured.RightOfUse,
            TotalUndiscounted = measured.TotalUndiscounted,
        };
        await versions.AddAsync(version, cancellationToken).ConfigureAwait(false);
        foreach (var line in measured.Lines)
        {
            line.LeaseContractId = contract.Id;
            line.ScheduleVersionId = version.Id;
            await lines.AddAsync(line, cancellationToken).ConfigureAwait(false);
        }

        if (postRecognition)
        {
            _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
            version.JournalEntryId = await ledger.PostRecognitionAsync(contract, version, cancellationToken).ConfigureAwait(false);
            versions.Update(version);
        }

        return version;
    }
}
