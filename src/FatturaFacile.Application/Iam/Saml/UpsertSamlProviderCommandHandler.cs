// <copyright file="UpsertSamlProviderCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.Exceptions;
using FatturaFacile.Application.Iam.Audit;
using FatturaFacile.Application.Iam.Common;
using FatturaFacile.Application.Iam.Sso;
using FatturaFacile.Domain.Iam;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Iam.Saml;

/// <summary>
/// Handles <see cref="UpsertSamlProviderCommand"/>: the identity provider values come from the metadata (XML wins over
/// URL) and are overridden by explicit fields; the private key is protected at rest.
/// </summary>
/// <param name="providers">The providers.</param>
/// <param name="tenantProvider">The tenant context.</param>
/// <param name="currentUser">The current user.</param>
/// <param name="policies">The security policy.</param>
/// <param name="metadataClient">The metadata downloader.</param>
/// <param name="protector">The secret protector.</param>
/// <param name="urls">The service provider endpoints.</param>
/// <param name="audit">The audit trail.</param>
/// <param name="clock">The clock.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class UpsertSamlProviderCommandHandler(
    IRepository<SamlProvider> providers,
    ITenantProvider tenantProvider,
    ICurrentUserService currentUser,
    ISecurityPolicyProvider policies,
    ISamlMetadataClient metadataClient,
    ISecretProtector protector,
    ISamlServiceProviderUrls urls,
    ISecurityAuditWriter audit,
    IDateTimeProvider clock,
    IUnitOfWork unitOfWork) : IRequestHandler<UpsertSamlProviderCommand, SamlProviderDto>
{
    /// <inheritdoc/>
    public Task<SamlProviderDto> Handle(UpsertSamlProviderCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<SamlProviderDto> HandleCoreAsync(UpsertSamlProviderCommand command, CancellationToken cancellationToken)
    {
        var tenantId = tenantProvider.TenantId ?? throw new BadRequestException("missing_tenant_context", "A tenant context is required.");
        _ = currentUser.UserId ?? throw new UnauthenticatedException();
        if (command.Enabled.Value == false && (await policies.ForTenantAsync(tenantId, cancellationToken).ConfigureAwait(false)).SsoOnly)
        {
            throw RequestValidationException.ForField("enabled", "Single sign-on cannot be disabled while password sign-in is refused.");
        }

        var rows = await providers.ListAsync(p => p.TenantId == tenantId, cancellationToken).ConfigureAwait(false);
        var existing = rows.Count > 0 ? rows[0] : null;
        var metadata = await ReadMetadataAsync(command, cancellationToken).ConfigureAwait(false);
        var entityId = command.IdpEntityId.Value ?? metadata?.EntityId ?? existing?.IdpEntityId;
        var ssoUrl = command.IdpSsoUrl.Value ?? metadata?.SsoUrl ?? existing?.IdpSsoUrl;
        if (string.IsNullOrWhiteSpace(entityId))
        {
            throw RequestValidationException.ForField("idp_entity_id", "The identity provider entity id is required when no metadata is given.");
        }

        if (string.IsNullOrWhiteSpace(ssoUrl))
        {
            throw RequestValidationException.ForField("idp_sso_url", "The identity provider sign-on URL is required when no metadata is given.");
        }

        var name = command.Name.Value ?? string.Empty;
        var provider = existing ?? new SamlProvider(name, entityId, ssoUrl);
        provider.Connect(
            name,
            entityId,
            ssoUrl,
            command.IdpSloUrl.HasValue ? command.IdpSloUrl.Value : metadata?.SloUrl ?? provider.IdpSloUrl,
            command.IdpMetadataUrl.HasValue ? command.IdpMetadataUrl.Value : provider.IdpMetadataUrl,
            command.IdpCertificates.Value ?? metadata?.Certificates ?? provider.IdpCertificates);
        if (metadata is not null)
        {
            provider.MarkMetadataRefreshed(clock.UtcNow);
        }

        provider.MapAttributes(
            command.EmailAttribute.HasValue ? command.EmailAttribute.Value : provider.EmailAttribute,
            command.NameAttribute.HasValue ? command.NameAttribute.Value : provider.NameAttribute,
            command.RoleAttribute.HasValue ? command.RoleAttribute.Value : provider.RoleAttribute);
        provider.HandleRoles(
            command.RoleMapping.HasValue ? SsoRoleMapping.Serialize(command.RoleMapping.Value) : provider.RoleMappingJson,
            command.DefaultRole.HasValue ? command.DefaultRole.Value : provider.DefaultRole,
            command.SyncRoleOnLogin.Value ?? provider.SyncRoleOnLogin,
            command.JitProvisioning.Value ?? provider.JitProvisioning);
        provider.Allow(command.AllowedEmailDomains.Value ?? [], command.Enabled.Value ?? provider.Enabled);
        if (command.SpPrivateKey.HasValue || command.SpCertificate.HasValue)
        {
            provider.SetServiceProviderKey(
                command.SpPrivateKey.HasValue ? Protect(command.SpPrivateKey.Value) : provider.SpPrivateKeyProtected,
                command.SpCertificate.HasValue ? command.SpCertificate.Value : provider.SpCertificate);
        }

        if (existing is null)
        {
            provider.AssignTenant(tenantId);
            await providers.AddAsync(provider, cancellationToken).ConfigureAwait(false);
        }
        else
        {
            providers.Update(provider);
        }

        await audit.RecordAsync(new SecurityAuditRecord { EventType = SecurityAuditEvents.SamlConfigured, TenantId = tenantId }, cancellationToken).ConfigureAwait(false);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return SamlProviderDto.From(provider, urls.For(tenantId));
    }

    private string? Protect(string? privateKey) => string.IsNullOrWhiteSpace(privateKey) ? null : protector.Protect(privateKey);

    private async Task<SamlIdpMetadata?> ReadMetadataAsync(UpsertSamlProviderCommand command, CancellationToken cancellationToken)
    {
        if (!string.IsNullOrWhiteSpace(command.IdpMetadataXml.Value))
        {
            return SamlMetadataParser.Parse(command.IdpMetadataXml.Value)
                ?? throw RequestValidationException.ForField("idp_metadata_xml", "The metadata document is not a valid identity provider descriptor.");
        }

        if (string.IsNullOrWhiteSpace(command.IdpMetadataUrl.Value))
        {
            return null;
        }

        var xml = await metadataClient.FetchAsync(command.IdpMetadataUrl.Value, cancellationToken).ConfigureAwait(false);
        return SamlMetadataParser.Parse(xml)
            ?? throw RequestValidationException.ForField("idp_metadata_url", "The metadata document is not a valid identity provider descriptor.");
    }
}
