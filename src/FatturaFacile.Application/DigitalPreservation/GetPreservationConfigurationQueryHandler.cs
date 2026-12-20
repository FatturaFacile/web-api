// <copyright file="GetPreservationConfigurationQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.DigitalPreservation;

/// <summary>Reads the digital preservation configuration; a company that never saved one gets the defaults.</summary>
/// <param name="store">The configuration store.</param>
public sealed class GetPreservationConfigurationQueryHandler(PreservationConfigurationStore store)
    : IRequestHandler<GetPreservationConfigurationQuery, PreservationConfigurationDto>
{
    /// <inheritdoc/>
    public Task<PreservationConfigurationDto> Handle(GetPreservationConfigurationQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(cancellationToken);
    }

    private async Task<PreservationConfigurationDto> HandleCoreAsync(CancellationToken cancellationToken) =>
        PreservationConfigurationPresenter.Present(await store.FindAsync(cancellationToken).ConfigureAwait(false));
}
