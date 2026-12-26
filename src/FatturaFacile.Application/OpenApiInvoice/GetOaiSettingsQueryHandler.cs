// <copyright file="GetOaiSettingsQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.OpenApiInvoice;

/// <summary>Handles <see cref="GetOaiSettingsQuery"/>.</summary>
/// <param name="store">The rows of the company.</param>
/// <param name="presenter">The presenter.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class GetOaiSettingsQueryHandler(OaiStore store, OaiSettingPresenter presenter, IUnitOfWork unitOfWork)
    : IRequestHandler<GetOaiSettingsQuery, OaiSettingDto>
{
    /// <inheritdoc/>
    public Task<OaiSettingDto> Handle(GetOaiSettingsQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<OaiSettingDto> HandleCoreAsync(GetOaiSettingsQuery request, CancellationToken cancellationToken)
    {
        var setting = await store.CurrentOrCreateAsync(cancellationToken).ConfigureAwait(false);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return presenter.Present(setting, request.RequestBaseUrl);
    }
}
