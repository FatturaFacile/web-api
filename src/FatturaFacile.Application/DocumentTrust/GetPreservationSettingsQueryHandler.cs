// <copyright file="GetPreservationSettingsQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.DocumentTrust;

/// <summary>Handles <see cref="GetPreservationSettingsQuery"/>.</summary>
/// <param name="store">The settings store.</param>
public sealed class GetPreservationSettingsQueryHandler(PreservationSettingsStore store)
    : IRequestHandler<GetPreservationSettingsQuery, PreservationSettingsDto>
{
    /// <inheritdoc/>
    public Task<PreservationSettingsDto> Handle(GetPreservationSettingsQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(cancellationToken);
    }

    private async Task<PreservationSettingsDto> HandleCoreAsync(CancellationToken cancellationToken) =>
        PreservationSettingsPresenter.Present(await store.FindAsync(cancellationToken).ConfigureAwait(false));
}
