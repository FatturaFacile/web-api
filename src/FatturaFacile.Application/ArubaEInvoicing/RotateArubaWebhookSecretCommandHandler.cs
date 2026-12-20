// <copyright file="RotateArubaWebhookSecretCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.ArubaEInvoicing;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.ArubaEInvoicing;

/// <summary>
/// Handles <see cref="RotateArubaWebhookSecretCommand"/>: owners and administrators only. The new secret is stored protected and shown in this answer
/// only, because Aruba has to be given it.
/// </summary>
/// <param name="access">The access rules.</param>
/// <param name="store">The configuration store.</param>
/// <param name="vault">The vault of the secrets.</param>
/// <param name="configurations">The configurations.</param>
/// <param name="presenter">The presenter.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class RotateArubaWebhookSecretCommandHandler(
    ArubaManagerAccess access,
    ArubaConfigurationStore store,
    ArubaCredentialVault vault,
    IRepository<ArubaConfiguration> configurations,
    ArubaConfigurationPresenter presenter,
    IUnitOfWork unitOfWork)
    : IRequestHandler<RotateArubaWebhookSecretCommand, ArubaConfigurationDto>
{
    /// <inheritdoc/>
    public Task<ArubaConfigurationDto> Handle(RotateArubaWebhookSecretCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(cancellationToken);
    }

    private async Task<ArubaConfigurationDto> HandleCoreAsync(CancellationToken cancellationToken)
    {
        _ = await access.RequireAsync(cancellationToken).ConfigureAwait(false);
        var configuration = await store.RequireAsync(cancellationToken).ConfigureAwait(false);
        var secret = vault.RotateWebhookSecret(configuration);
        configurations.Update(configuration);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return await presenter.PresentAsync(configuration, secret, cancellationToken).ConfigureAwait(false);
    }
}
