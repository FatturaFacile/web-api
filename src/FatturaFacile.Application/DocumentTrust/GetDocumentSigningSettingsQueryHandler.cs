// <copyright file="GetDocumentSigningSettingsQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Domain.DocumentTrust;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.DocumentTrust;

/// <summary>Handles <see cref="GetDocumentSigningSettingsQuery"/>.</summary>
/// <param name="settings">The signing settings.</param>
/// <param name="clock">The clock.</param>
public sealed class GetDocumentSigningSettingsQueryHandler(IRepository<DocumentSigningSetting> settings, IDateTimeProvider clock)
    : IRequestHandler<GetDocumentSigningSettingsQuery, DocumentSigningSettingsDto>
{
    /// <inheritdoc/>
    public Task<DocumentSigningSettingsDto> Handle(GetDocumentSigningSettingsQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(cancellationToken);
    }

    private async Task<DocumentSigningSettingsDto> HandleCoreAsync(CancellationToken cancellationToken)
    {
        var rows = await settings.ListAsync(predicate: null, cancellationToken).ConfigureAwait(false);
        return DocumentSigningSettingsPresenter.Present(rows.OrderBy(r => r.CreatedAt).ThenBy(r => r.Id).FirstOrDefault(), clock.UtcNow);
    }
}
