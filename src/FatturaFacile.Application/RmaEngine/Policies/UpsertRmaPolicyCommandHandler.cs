// <copyright file="UpsertRmaPolicyCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.RmaEngine.Common;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.RmaEngine;
using MediatR;

namespace FatturaFacile.Application.RmaEngine.Policies;

/// <summary>
/// Handles <see cref="UpsertRmaPolicyCommand"/> (Laravel "RmaPolicyService::upsert"): one policy per company and legal entity, kept by
/// approvers only.
/// </summary>
/// <param name="policies">The policies.</param>
/// <param name="access">The approvers of the returns.</param>
/// <param name="tenants">The tenant provider.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class UpsertRmaPolicyCommandHandler(
    IRepository<RmaPolicy> policies,
    RmaEngineApprovalAccess access,
    ITenantProvider tenants,
    IUnitOfWork unitOfWork) : IRequestHandler<UpsertRmaPolicyCommand, RmaPolicyDto>
{
    /// <inheritdoc/>
    public Task<RmaPolicyDto> Handle(UpsertRmaPolicyCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<RmaPolicyDto> HandleCoreAsync(UpsertRmaPolicyCommand command, CancellationToken cancellationToken)
    {
        await access.EnsureApproverAsync(cancellationToken).ConfigureAwait(false);
        var legalEntityId = command.LegalEntityId.Value;
        var existing = (await policies.ListAsync(p => p.LegalEntityId == legalEntityId, cancellationToken).ConfigureAwait(false)).FirstOrDefault();
        var policy = existing is null ? null : await policies.GetByIdAsync(existing.Id, cancellationToken).ConfigureAwait(false);
        var isNew = policy is null;
        policy ??= new RmaPolicy(command.FiscalCountry.Value!);
        policy.Revise(
            command.FiscalCountry.Value!,
            command.ReturnWindowDays.Value!.Value,
            command.WarrantyMonths.Value!.Value,
            command.RestockingFeePercent.Value!.Value,
            command.DefaultCarrierCode.Value,
            command.RequireLotMatch.Value ?? true,
            command.IsActive.Value ?? true);
        if (isNew)
        {
            policy.AssignTenant(tenants.TenantId);
            policy.SetLegalEntity(legalEntityId);
            await policies.AddAsync(policy, cancellationToken).ConfigureAwait(false);
        }
        else
        {
            policies.Update(policy);
        }

        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return RmaPolicyDto.From(policy);
    }
}
