// <copyright file="GetAiSettingsQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.AiCognitive.Common;
using MediatR;

namespace FatturaFacile.Application.DocumentManagement;

/// <summary>Handles <see cref="GetAiSettingsQuery"/>.</summary>
/// <param name="access">The access rules.</param>
/// <param name="consent">The consent of the company.</param>
public sealed class GetAiSettingsQueryHandler(DmsAccess access, ITenantAiConsent consent)
    : IRequestHandler<GetAiSettingsQuery, DmsAiSettingsDto>
{
    /// <inheritdoc/>
    public Task<DmsAiSettingsDto> Handle(GetAiSettingsQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(cancellationToken);
    }

    private async Task<DmsAiSettingsDto> HandleCoreAsync(CancellationToken cancellationToken)
    {
        _ = await access.RequireManagerAsync(cancellationToken).ConfigureAwait(false);
        return new DmsAiSettingsDto(await consent.AllowsExternalProvidersAsync(cancellationToken).ConfigureAwait(false));
    }
}
