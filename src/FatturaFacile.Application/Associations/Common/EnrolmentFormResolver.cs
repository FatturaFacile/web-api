// <copyright file="EnrolmentFormResolver.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Domain.Associations;
using FatturaFacile.Domain.Enums;
using FatturaFacile.Domain.Platform;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.Associations.Common;

/// <summary>Public enrolment routes: the random token of the link is the only thing that selects the tenant.</summary>
/// <param name="crossTenantForms">The cross-tenant reader of the forms.</param>
/// <param name="tenants">The tenants.</param>
/// <param name="tenantProvider">The tenant provider.</param>
public sealed class EnrolmentFormResolver(
    ICrossTenantReader<AssociationEnrolmentForm> crossTenantForms,
    IRepository<Tenant> tenants,
    ITenantProvider tenantProvider)
{
    /// <summary>Finds the form of a public token and binds its tenant.</summary>
    /// <param name="token">The public token.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The form and its tenant.</returns>
    public Task<(AssociationEnrolmentForm Form, Tenant Tenant)> ResolveAsync(string? token, CancellationToken cancellationToken) =>
        ResolveCoreAsync(token, cancellationToken);

    private async Task<(AssociationEnrolmentForm Form, Tenant Tenant)> ResolveCoreAsync(string? token, CancellationToken cancellationToken)
    {
        var found = string.IsNullOrWhiteSpace(token)
            ? []
            : await crossTenantForms.ListAsync(f => f.PublicToken == token, cancellationToken).ConfigureAwait(false);
        var form = found.Count > 0 ? found[0] : null;
        if (form?.TenantId is not { } tenantId)
        {
            throw AssociationErrors.NotFound("This enrolment link does not exist.");
        }

        var tenant = await tenants.GetByIdAsync(tenantId, cancellationToken).ConfigureAwait(false);
        if (tenant is null || tenant.Status != TenantStatus.Active)
        {
            throw AssociationErrors.NotFound("This enrolment link does not exist.");
        }

        if (tenant.IsMaintenance)
        {
            throw AssociationErrors.MaintenanceMode();
        }

        tenantProvider.SetTenant(tenantId);
        return (form, tenant);
    }
}
