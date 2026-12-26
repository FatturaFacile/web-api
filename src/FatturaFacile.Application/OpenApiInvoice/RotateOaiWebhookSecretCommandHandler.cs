// <copyright file="RotateOaiWebhookSecretCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Iam.Common;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.OpenApiInvoice;

/// <summary>Handles <see cref="RotateOaiWebhookSecretCommand"/>.</summary>
/// <param name="store">The rows of the company.</param>
/// <param name="secrets">The secret protector.</param>
/// <param name="presenter">The presenter.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class RotateOaiWebhookSecretCommandHandler(OaiStore store, ISecretProtector secrets, OaiSettingPresenter presenter, IUnitOfWork unitOfWork)
    : IRequestHandler<RotateOaiWebhookSecretCommand, OaiSettingDto>
{
    /// <inheritdoc/>
    public Task<OaiSettingDto> Handle(RotateOaiWebhookSecretCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<OaiSettingDto> HandleCoreAsync(RotateOaiWebhookSecretCommand request, CancellationToken cancellationToken)
    {
        var setting = await store.CurrentOrCreateAsync(cancellationToken).ConfigureAwait(false);
        var secret = OaiStore.NewWebhookSecret();
        setting.WebhookSecret = secrets.Protect(secret);
        foreach (var configuration in await store.ConfigurationsAsync(country: null, cancellationToken).ConfigureAwait(false))
        {
            configuration.WebhooksRegisteredAt = null;
        }

        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return presenter.Present(setting, request.RequestBaseUrl, secret);
    }
}
