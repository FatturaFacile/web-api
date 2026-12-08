// <copyright file="UpdateSdiConfigurationCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.Iam.Common;
using FatturaFacile.Application.Messaging;
using FatturaFacile.Domain.Platform;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.Sdi;
using MediatR;

namespace FatturaFacile.Application.Sdi.Setup;

/// <summary>
/// Handles <see cref="UpdateSdiConfigurationCommand"/>. The certificate and its password are stored encrypted.
/// </summary>
/// <param name="configurations">The configurations.</param>
/// <param name="tenants">The tenants.</param>
/// <param name="tenantProvider">The tenant provider.</param>
/// <param name="secrets">The secret protector.</param>
public sealed class UpdateSdiConfigurationCommandHandler(
    IRepository<SdiConfiguration> configurations,
    IRepository<Tenant> tenants,
    ITenantProvider tenantProvider,
    ISecretProtector secrets)
    : IRequestHandler<UpdateSdiConfigurationCommand, SdiConfigurationDto>
{
    /// <inheritdoc />
    public Task<SdiConfigurationDto> Handle(UpdateSdiConfigurationCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private static bool Flag(Optional<bool?> value, bool current) => value.HasValue ? value.Value ?? false : current;

    private static void Apply(SdiConfiguration configuration, UpdateSdiConfigurationCommand request)
    {
        configuration.SetTransmitter(
            request.TransmitterCountryCode.Or(configuration.TransmitterCountryCode),
            request.TransmitterFiscalCode.Or(configuration.TransmitterFiscalCode));
        configuration.SetRouting(
            request.ChannelType.Or(configuration.ChannelType),
            request.DefaultCodiceDestinatario.Or(configuration.DefaultCodiceDestinatario)!,
            request.PecAddress.Or(configuration.PecAddress));
        configuration.SetSignature(
            request.SignatureMode.Or(configuration.SignatureMode)!,
            request.CertificateReference.Or(configuration.CertificateReference),
            Flag(request.AutoSignOnSend, configuration.AutoSignOnSend),
            Flag(request.LegalArchivingEnabled, configuration.LegalArchivingEnabled));
        configuration.EnableSandboxSimulator(Flag(request.SandboxSimulatorEnabled, configuration.SandboxSimulatorEnabled));
    }

    private async Task<SdiConfigurationDto> HandleCoreAsync(UpdateSdiConfigurationCommand request, CancellationToken cancellationToken)
    {
        var tenantId = tenantProvider.TenantId ?? Guid.Empty;
        var stored = await configurations.ListAsync(c => c.TenantId == tenantId, cancellationToken).ConfigureAwait(false);
        var configuration = stored.Count > 0
            ? await configurations.GetByIdAsync(stored[0].Id, cancellationToken).ConfigureAwait(false)
            : null;
        if (configuration is null)
        {
            configuration = new SdiConfiguration();
            configuration.AssignTenant(tenantId);
            await configurations.AddAsync(configuration, cancellationToken).ConfigureAwait(false);
        }

        Apply(configuration, request);
        if (request.Certificate is { } certificate)
        {
            configuration.StoreCertificate(secrets.Protect(JsonSerializer.Serialize(new Dictionary<string, string>(StringComparer.Ordinal)
            {
                ["pkcs12"] = Convert.ToBase64String(certificate.Span),
                ["password"] = request.CertificatePassword ?? string.Empty,
            })));
        }

        var tenant = await tenants.GetByIdAsync(tenantId, cancellationToken).ConfigureAwait(false);
        return SdiConfigurationPresenter.Present(configuration, tenant);
    }
}
