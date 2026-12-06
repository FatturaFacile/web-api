// <copyright file="ExecuteDsarErasureCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.Platform;
using FatturaFacile.Domain.Privacy;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Privacy.Governance.Dsar;

/// <summary>
/// Handles <see cref="ExecuteDsarErasureCommand"/> (Laravel "DsarService::executeErasure"): only an open erasure request with
/// a verified identity and a linked subject record is executed (422 otherwise). Records under a fiscal retention duty are
/// kept and the request ends "partially_refused_fiscal_retention" with the legal justification of the country of the tenant.
/// </summary>
/// <param name="requests">The request repository.</param>
/// <param name="tenants">The tenant repository.</param>
/// <param name="tenantProvider">The active tenant.</param>
/// <param name="subjectData">The personal data of the subject.</param>
/// <param name="clock">The clock.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class ExecuteDsarErasureCommandHandler(
    IRepository<DsarRequest> requests,
    IRepository<Tenant> tenants,
    ITenantProvider tenantProvider,
    IDsarSubjectData subjectData,
    IDateTimeProvider clock,
    IUnitOfWork unitOfWork)
    : IRequestHandler<ExecuteDsarErasureCommand, DsarErasureResultDto>
{
    /// <inheritdoc/>
    public Task<DsarErasureResultDto> Handle(ExecuteDsarErasureCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private static void EnsureExecutable(DsarRequest dsar)
    {
        if (!string.Equals(dsar.RequestType, DsarRequestTypes.Erasure, StringComparison.Ordinal))
        {
            throw new BusinessRuleViolationException("dsar_not_erasure", "Only an erasure request can be executed.");
        }

        if (dsar.IdentityVerifiedAt is null)
        {
            throw new BusinessRuleViolationException("dsar_identity_not_verified", "The identity of the requester must be verified before any erasure.");
        }

        if (dsar.IsClosed)
        {
            throw new BusinessRuleViolationException("dsar_closed", "The request is already closed.");
        }

        if (string.IsNullOrEmpty(dsar.SubjectEntityId))
        {
            throw new BusinessRuleViolationException("dsar_subject_not_linked", "The request is not linked to a subject record.");
        }
    }

    private async Task<DsarErasureResultDto> HandleCoreAsync(ExecuteDsarErasureCommand command, CancellationToken cancellationToken)
    {
        var dsar = await requests.GetByIdAsync(command.Id, cancellationToken).ConfigureAwait(false)
            ?? throw EntityNotFoundException.For(nameof(DsarRequest), command.Id);
        EnsureExecutable(dsar);
        var entityId = dsar.SubjectEntityId!;
        var report = await subjectData.InspectFiscalLockAsync(dsar.SubjectType, entityId, cancellationToken).ConfigureAwait(false);
        var tenant = tenantProvider.TenantId is { } tenantId ? await tenants.GetByIdAsync(tenantId, cancellationToken).ConfigureAwait(false) : null;
        var justification = report.IsLocked ? ErasureRefusalJustifications.For(tenant?.Country, report) : null;
        var status = report.IsLocked ? DsarStatuses.PartiallyRefusedFiscalRetention : DsarStatuses.Completed;
        if (command.DryRun)
        {
            var preview = await subjectData.PreviewErasureAsync(dsar.SubjectType, entityId, report.IsLocked, cancellationToken).ConfigureAwait(false);
            return new DsarErasureResultDto(DryRun: true, status, report, preview, report.Records, justification);
        }

        var erased = await subjectData.EraseAsync(dsar.SubjectType, entityId, report.IsLocked, cancellationToken).ConfigureAwait(false);
        dsar.CompleteErasure(report.IsLocked, clock.UtcNow, justification);
        requests.Update(dsar);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return new DsarErasureResultDto(DryRun: false, status, report, erased, report.Records, justification);
    }
}
