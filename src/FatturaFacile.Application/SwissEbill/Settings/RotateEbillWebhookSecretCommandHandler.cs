// <copyright file="RotateEbillWebhookSecretCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Iam.Common;
using FatturaFacile.Application.SwissEbill.Common;
using MediatR;

namespace FatturaFacile.Application.SwissEbill.Settings;

/// <summary>
/// Handles <see cref="RotateEbillWebhookSecretCommand"/>.
/// </summary>
/// <param name="settings">The issuers.</param>
/// <param name="secrets">The secret protector.</param>
public sealed class RotateEbillWebhookSecretCommandHandler(EbillSettingStore settings, ISecretProtector secrets)
    : IRequestHandler<RotateEbillWebhookSecretCommand, EbillSettingDto>
{
    /// <inheritdoc />
    public Task<EbillSettingDto> Handle(RotateEbillWebhookSecretCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<EbillSettingDto> HandleCoreAsync(RotateEbillWebhookSecretCommand request, CancellationToken cancellationToken)
    {
        var setting = request.IssuerId is { } id
            ? await settings.RequireAsync(id, cancellationToken).ConfigureAwait(false)
            : await settings.CurrentOrCreateAsync(cancellationToken).ConfigureAwait(false);
        var secret = EbillWebhookSecrets.Generate();
        setting.StoreWebhookSecret(secrets.Protect(secret));
        return EbillSettingPresenter.Present(setting) with { WebhookSecret = secret };
    }
}
