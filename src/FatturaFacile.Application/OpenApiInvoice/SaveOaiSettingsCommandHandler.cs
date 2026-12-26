// <copyright file="SaveOaiSettingsCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Iam.Common;
using FatturaFacile.Domain.OpenApiInvoice;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.OpenApiInvoice;

/// <summary>Handles <see cref="SaveOaiSettingsCommand"/>. Another token or host forgets the last connection test.</summary>
/// <param name="store">The rows of the company.</param>
/// <param name="secrets">The secret protector.</param>
/// <param name="presenter">The presenter.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class SaveOaiSettingsCommandHandler(OaiStore store, ISecretProtector secrets, OaiSettingPresenter presenter, IUnitOfWork unitOfWork)
    : IRequestHandler<SaveOaiSettingsCommand, OaiSettingDto>
{
    /// <inheritdoc/>
    public Task<OaiSettingDto> Handle(SaveOaiSettingsCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<OaiSettingDto> HandleCoreAsync(SaveOaiSettingsCommand request, CancellationToken cancellationToken)
    {
        var setting = await store.CurrentOrCreateAsync(cancellationToken).ConfigureAwait(false);
        var token = string.IsNullOrWhiteSpace(request.ApiToken) ? null : request.ApiToken.Trim();
        var connectionChanged = token is not null
            || (request.Environment is not null && !string.Equals(request.Environment, setting.Environment, StringComparison.Ordinal));

        setting.IsEnabled = request.IsEnabled ?? setting.IsEnabled;
        setting.Environment = request.Environment ?? setting.Environment;
        setting.TimeoutSeconds = request.TimeoutSeconds ?? setting.TimeoutSeconds;
        setting.AutoSyncInvoices = request.AutoSyncInvoices ?? setting.AutoSyncInvoices;
        if (request.EnabledCountries is { } countries)
        {
            setting.EnabledCountries = string.Join(',', countries.Distinct(StringComparer.Ordinal));
        }

        if (token is not null)
        {
            setting.ApiToken = secrets.Protect(token);
        }

        if (connectionChanged)
        {
            setting.ConnectionStatus = OaiConnectionStatuses.Unknown;
            setting.LastConnectionMessage = null;
        }

        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return presenter.Present(setting, request.RequestBaseUrl);
    }
}
