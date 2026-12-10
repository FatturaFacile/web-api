// <copyright file="ApproveTenantAccessRequestCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Iam.Audit;
using FatturaFacile.Domain.Enums;
using FatturaFacile.Domain.Platform;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Platform.Admin;

/// <summary>
/// Handles <see cref="ApproveTenantAccessRequestCommand"/>: reuses the company that already carries the requested tax
/// identifier, or creates it and makes the requester its owner.
/// </summary>
/// <param name="tenants">The tenant repository.</param>
/// <param name="decider">The shared decision steps.</param>
/// <param name="outcome">The shared closing steps.</param>
public sealed class ApproveTenantAccessRequestCommandHandler(IRepository<Tenant> tenants, TenantAccessRequestDecider decider, TenantAccessRequestOutcome outcome)
    : IRequestHandler<ApproveTenantAccessRequestCommand, TenantAccessRequestDto>
{
    /// <inheritdoc/>
    public Task<TenantAccessRequestDto> Handle(ApproveTenantAccessRequestCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private static Tenant CreateTenant(TenantAccessRequest request)
    {
        var country = request.RequestedCountry;
        var canonical = TaxIdentifier.Normalize(request.RequestedTaxId, country) ?? request.RequestedTaxId;
        var isSwiss = string.Equals(country, "CH", StringComparison.Ordinal);
        var tenant = new Tenant(request.RequestedCompanyName, request.RequestedCompanyName, country, SupportedCountries.DefaultCurrency(country));
        var uid = canonical.StartsWith("CHE", StringComparison.Ordinal) && canonical.Length == 12 ? TaxIdentifier.FormatUid(canonical) : request.RequestedTaxId;
        tenant.SetFiscalIdentifiers(fiscalCode: null, vatNumber: isSwiss ? null : request.RequestedTaxId, uidNumber: isSwiss ? uid : null);
        return tenant;
    }

    private async Task<Tenant?> FindExistingAsync(TenantAccessRequest request, CancellationToken cancellationToken)
    {
        if (request.TenantId is { } tenantId)
        {
            return await tenants.GetByIdAsync(tenantId, cancellationToken).ConfigureAwait(false);
        }

        var country = request.RequestedCountry;
        var canonical = TaxIdentifier.Normalize(request.RequestedTaxId, country) ?? request.RequestedTaxId;
        var candidates = await tenants.ListAsync(
            t => t.Status == TenantStatus.Active && (country == "IT" || country == "CH" || t.Country == country),
            cancellationToken).ConfigureAwait(false);
        return TaxIdentifier.FindTenant(candidates.OrderBy(t => t.CreatedAt), canonical, country);
    }

    private async Task<TenantAccessRequestDto> HandleCoreAsync(ApproveTenantAccessRequestCommand command, CancellationToken cancellationToken)
    {
        var (request, account) = await decider.LoadDecidableAsync(command.RequestId, cancellationToken).ConfigureAwait(false);
        var tenant = await FindExistingAsync(request, cancellationToken).ConfigureAwait(false);
        var isNew = tenant is null;
        if (tenant is null)
        {
            tenant = CreateTenant(request);
            await tenants.AddAsync(tenant, cancellationToken).ConfigureAwait(false);
        }

        await decider.GrantAccessAsync(request, tenant.Id, command.Role ?? (isNew ? TenantRoles.Owner : TenantRoles.Member), cancellationToken).ConfigureAwait(false);
        return await outcome.CompleteAsync(request, account, SecurityAuditEvents.AccessRequestApproved, cancellationToken).ConfigureAwait(false);
    }
}
