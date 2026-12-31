// <copyright file="RequestAffiliationCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.Associations.Common;
using FatturaFacile.Domain.Associations;
using FatturaFacile.Domain.Enums;
using FatturaFacile.Domain.Platform;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Associations.Network;

/// <summary>Handles <see cref="RequestAffiliationCommand"/>.</summary>
/// <param name="gate">The capabilities.</param>
/// <param name="everySetting">The settings of every company.</param>
/// <param name="tenants">The companies.</param>
/// <param name="links">The affiliations.</param>
/// <param name="tenantProvider">The active company.</param>
/// <param name="timeProvider">The clock.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class RequestAffiliationCommandHandler(
    AssociationCapabilityGate gate,
    ICrossTenantReader<AssociationSetting> everySetting,
    IRepository<Tenant> tenants,
    IRepository<AssociationNetworkLink> links,
    ITenantProvider tenantProvider,
    TimeProvider timeProvider,
    IUnitOfWork unitOfWork)
    : IRequestHandler<RequestAffiliationCommand, AffiliationRequestDto>
{
    /// <inheritdoc/>
    public Task<AffiliationRequestDto> Handle(RequestAffiliationCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<AffiliationRequestDto> HandleCoreAsync(RequestAffiliationCommand request, CancellationToken cancellationToken)
    {
        await gate.RequireNetworkAsync(cancellationToken).ConfigureAwait(false);
        var parentId = tenantProvider.TenantId ?? throw AssociationErrors.CapabilityForbidden();
        var code = request.AffiliationCode;
        var found = await everySetting.ListAsync(s => s.NetworkCode == code, cancellationToken).ConfigureAwait(false);
        if (found.Count == 0 || found[0].TenantId is not { } affiliateId
            || await tenants.GetByIdAsync(affiliateId, cancellationToken).ConfigureAwait(false) is not { Status: TenantStatus.Active } affiliate)
        {
            throw AssociationErrors.RuleViolation("associations.network_code_unknown", "Unknown affiliation code.");
        }

        if (affiliateId == parentId)
        {
            throw AssociationErrors.RuleViolation("associations.network_self", "A body cannot affiliate to itself.");
        }

        if (affiliate.IsMaintenance)
        {
            throw AssociationErrors.MaintenanceMode();
        }

        // The row belongs to the affiliate: it is read and written inside its tenant, and nothing else is.
        tenantProvider.SetTenant(affiliateId);
        try
        {
            if (await links.AnyAsync(l => l.ParentTenantId == parentId, cancellationToken).ConfigureAwait(false))
            {
                throw AssociationErrors.Conflict("associations.network_already_linked", "This affiliate has already been asked.");
            }

            var link = new AssociationNetworkLink { ParentTenantId = parentId, RequestedAt = timeProvider.GetUtcNow().UtcDateTime };
            await links.AddAsync(link, cancellationToken).ConfigureAwait(false);
            _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
            return new AffiliationRequestDto(link.Status, link.RequestedAt);
        }
        finally
        {
            tenantProvider.SetTenant(parentId);
        }
    }
}
