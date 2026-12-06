// <copyright file="DeleteSamlProviderCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.Exceptions;
using FatturaFacile.Application.Iam.Audit;
using FatturaFacile.Application.Iam.Common;
using FatturaFacile.Domain.Iam;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Iam.Saml;

/// <summary>
/// Handles <see cref="DeleteSamlProviderCommand"/>: removing nothing is a success; removing the only way to sign in
/// is refused (422) while the tenant enforces single sign-on only.
/// </summary>
/// <param name="providers">The providers.</param>
/// <param name="ssoProviders">The OIDC providers (an enabled one keeps single sign-on usable).</param>
/// <param name="tenantProvider">The tenant context.</param>
/// <param name="policies">The security policy.</param>
/// <param name="audit">The audit trail.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class DeleteSamlProviderCommandHandler(
    IRepository<SamlProvider> providers,
    IRepository<SsoProvider> ssoProviders,
    ITenantProvider tenantProvider,
    ISecurityPolicyProvider policies,
    ISecurityAuditWriter audit,
    IUnitOfWork unitOfWork) : IRequestHandler<DeleteSamlProviderCommand, bool>
{
    /// <inheritdoc/>
    public Task<bool> Handle(DeleteSamlProviderCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(cancellationToken);
    }

    private async Task<bool> HandleCoreAsync(CancellationToken cancellationToken)
    {
        var tenantId = tenantProvider.TenantId ?? throw new BadRequestException("missing_tenant_context", "A tenant context is required.");
        var rows = await providers.ListAsync(p => p.TenantId == tenantId, cancellationToken).ConfigureAwait(false);
        if (rows.Count == 0)
        {
            return false;
        }

        var enforced = (await policies.ForTenantAsync(tenantId, cancellationToken).ConfigureAwait(false)).SsoOnly;
        if (enforced && !await ssoProviders.AnyAsync(p => p.TenantId == tenantId && p.Enabled, cancellationToken).ConfigureAwait(false))
        {
            throw RequestValidationException.ForField("sso_only", "Switch off single sign-on only before removing the provider.");
        }

        providers.Remove(rows[0]);
        await audit.RecordAsync(new SecurityAuditRecord { EventType = SecurityAuditEvents.SamlRemoved, TenantId = tenantId }, cancellationToken).ConfigureAwait(false);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return true;
    }
}
