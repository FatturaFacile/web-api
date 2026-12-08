// <copyright file="UpdateSdiChannelCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Security.Cryptography;
using System.Text.Json;
using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.Iam.Common;
using FatturaFacile.Application.Sdi.Common;
using FatturaFacile.Domain.Platform;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Sdi.Channels;

/// <summary>
/// Handles <see cref="UpdateSdiChannelCommand"/>. Passwords, provider credentials and the webhook secret are stored encrypted.
/// </summary>
/// <param name="tenants">The tenants.</param>
/// <param name="memberships">The memberships.</param>
/// <param name="tenantProvider">The tenant provider.</param>
/// <param name="currentUser">The current user.</param>
/// <param name="secrets">The secret protector.</param>
public sealed class UpdateSdiChannelCommandHandler(
    IRepository<Tenant> tenants,
    IRepository<TenantMembership> memberships,
    ITenantProvider tenantProvider,
    ICurrentUserService currentUser,
    ISecretProtector secrets)
    : IRequestHandler<UpdateSdiChannelCommand, SdiChannelDto>
{
    private const int GeneratedSecretLength = 40;
    private const string SecretAlphabet = "abcdefghijklmnopqrstuvwxyzABCDEFGHIJKLMNOPQRSTUVWXYZ0123456789";

    private static readonly string[] CredentialKeys = ["token", "email", "password", "api_key"];

    /// <inheritdoc />
    public Task<SdiChannelDto> Handle(UpdateSdiChannelCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private static void ApplyMailbox(Tenant tenant, UpdateSdiChannelCommand request, ISecretProtector protector)
    {
        if (request.PecEmail is not null)
        {
            tenant.ChangePecEmail(request.PecEmail);
        }

        tenant.ConfigureSdiPecServers(
            request.PecSmtpHost ?? tenant.SdiPecSmtpHost,
            request.PecSmtpPort ?? tenant.SdiPecSmtpPort,
            request.PecImapHost ?? tenant.SdiPecImapHost,
            request.PecImapPort ?? tenant.SdiPecImapPort);
        tenant.SetSdiPecLogin(
            request.PecUsername ?? tenant.SdiPecUsername,
            request.PecPassword is null ? tenant.SdiPecPassword : protector.Protect(request.PecPassword));
        if (request.PecAddress is not null)
        {
            // Stored in lower case, as Laravel does.
            tenant.RecordSdiPecState(string.Concat(request.PecAddress.Select(char.ToLowerInvariant)), tenant.SdiPecFirstSentAt);
        }
    }

    private static void ApplyCompliance(Tenant tenant, UpdateSdiChannelCommand request)
    {
        tenant.SetSdiCompliance(
            request.SignOutgoing.HasValue ? request.SignOutgoing.Value ?? false : tenant.SdiSignOutgoing,
            request.AdeTelematicAddressRegistered.HasValue ? request.AdeTelematicAddressRegistered.Value ?? false : tenant.AdeTelematicAddressRegistered,
            request.AdeConservationAgreementAt ?? tenant.AdeConservationAgreementAt);
        if (request.ZeroRateNature.HasValue)
        {
            tenant.MergeSettings(new Dictionary<string, JsonElement>(StringComparer.Ordinal)
            {
                [SdiChannelPresenter.ZeroRateNatureSetting] = JsonSerializer.SerializeToElement(request.ZeroRateNature.Value),
            });
        }
    }

    private async Task<SdiChannelDto> HandleCoreAsync(UpdateSdiChannelCommand request, CancellationToken cancellationToken)
    {
        var tenant = await SdiChannelManagers.RequireTenantAsync(tenants, memberships, tenantProvider, currentUser, cancellationToken).ConfigureAwait(false);
        tenant.ChooseSdiChannel(request.Channel);
        if (request.Environment is { HasValue: true, Value: { } environment })
        {
            tenant.ChooseSdiEnvironment(environment);
        }

        ApplyMailbox(tenant, request, secrets);
        ApplyProviderSecrets(tenant, request);
        ApplyCompliance(tenant, request);
        return SdiChannelPresenter.Present(secrets, tenant);
    }

    private void ApplyProviderSecrets(Tenant tenant, UpdateSdiChannelCommand request)
    {
        var credentials = tenant.SdiApiCredentials;
        if (request.Credentials is not null)
        {
            var merged = SdiChannelPresenter.Credentials(secrets, tenant);
            foreach (var key in CredentialKeys)
            {
                if (request.Credentials.TryGetValue(key, out var value) && !string.IsNullOrEmpty(value))
                {
                    merged[key] = value;
                }
            }

            credentials = secrets.Protect(JsonSerializer.Serialize(merged));
        }

        var webhook = request.WebhookSecret is not null
            ? secrets.Protect(request.WebhookSecret)
            : tenant.SdiWebhookSecret ?? secrets.Protect(RandomNumberGenerator.GetString(SecretAlphabet, GeneratedSecretLength));
        tenant.SetSdiProviderSecrets(credentials, webhook);
    }
}
