// <copyright file="UpdateArubaConfigurationCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.ArubaEInvoicing;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.Sdi;
using MediatR;

namespace FatturaFacile.Application.ArubaEInvoicing;

/// <summary>
/// Handles <see cref="UpdateArubaConfigurationCommand"/>: owners and administrators only. The credentials are stored protected; a webhook secret is
/// generated with the first configuration and shown once, then only <see cref="RotateArubaWebhookSecretCommand"/> replaces it.
/// </summary>
/// <param name="access">The access rules.</param>
/// <param name="store">The configuration store.</param>
/// <param name="configurations">The configurations.</param>
/// <param name="vault">The vault of the secrets.</param>
/// <param name="presenter">The presenter.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class UpdateArubaConfigurationCommandHandler(
    ArubaManagerAccess access,
    ArubaConfigurationStore store,
    IRepository<ArubaConfiguration> configurations,
    ArubaCredentialVault vault,
    ArubaConfigurationPresenter presenter,
    IUnitOfWork unitOfWork)
    : IRequestHandler<UpdateArubaConfigurationCommand, ArubaConfigurationDto>
{
    /// <inheritdoc/>
    public Task<ArubaConfigurationDto> Handle(UpdateArubaConfigurationCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private static string? Trimmed(string? value) => string.IsNullOrWhiteSpace(value) ? null : value.Trim();

    private static void Apply(ArubaConfiguration configuration, UpdateArubaConfigurationCommand request)
    {
        configuration.Environment = request.Environment!;
        if (request.CodiceDestinatario is { } code)
        {
            configuration.CodiceDestinatario = code.ToUpperInvariant();
        }

        if (request.SenderVatCode.HasValue)
        {
            configuration.SenderVatCode = Trimmed(request.SenderVatCode.Value);
        }

        if (request.SenderCountryCode is { } country)
        {
            configuration.SenderCountryCode = country.ToUpperInvariant();
        }

        if (request.AutoSign is { } autoSign)
        {
            configuration.AutoSign = autoSign;
        }

        if (request.Enabled is { } enabled)
        {
            configuration.Enabled = enabled;
        }

        if (request.Tier is { } tier)
        {
            configuration.Tier = tier;
            configuration.HourlyLimit = ArubaTier.All[tier].HourlyLimit;
            configuration.AnnualLimit = ArubaTier.All[tier].AnnualLimit;
        }
    }

    private async Task<ArubaConfigurationDto> HandleCoreAsync(UpdateArubaConfigurationCommand request, CancellationToken cancellationToken)
    {
        var tenant = await access.RequireAsync(cancellationToken).ConfigureAwait(false);
        var configuration = await store.FindAsync(cancellationToken).ConfigureAwait(false);
        var isNew = configuration is null;
        configuration ??= new ArubaConfiguration();
        Apply(configuration, request);
        if (request.Username is not null)
        {
            configuration.Username = vault.Protect(request.Username);
        }

        if (request.Password is not null)
        {
            configuration.Password = vault.Protect(request.Password);
        }

        var newSecret = isNew ? vault.RotateWebhookSecret(configuration) : null;
        if (request.ActivateChannel)
        {
            tenant.ChooseSdiChannel(SdiChannels.Aruba);
        }

        if (isNew)
        {
            await configurations.AddAsync(configuration, cancellationToken).ConfigureAwait(false);
        }
        else
        {
            configurations.Update(configuration);
        }

        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return await presenter.PresentAsync(configuration, newSecret, cancellationToken).ConfigureAwait(false);
    }
}
