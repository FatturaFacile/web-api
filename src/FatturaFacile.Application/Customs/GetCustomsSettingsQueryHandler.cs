// <copyright file="GetCustomsSettingsQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using AutoMapper;
using FatturaFacile.Domain.Customs;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Customs;

/// <summary>Handles <see cref="GetCustomsSettingsQuery"/>.</summary>
/// <param name="settings">The settings.</param>
/// <param name="mapper">The mapper.</param>
public sealed class GetCustomsSettingsQueryHandler(IRepository<CustomsSettings> settings, IMapper mapper)
    : IRequestHandler<GetCustomsSettingsQuery, CustomsSettingsDto>
{
    /// <inheritdoc/>
    public Task<CustomsSettingsDto> Handle(GetCustomsSettingsQuery request, CancellationToken cancellationToken) => HandleCoreAsync(cancellationToken);

    private async Task<CustomsSettingsDto> HandleCoreAsync(CancellationToken cancellationToken)
    {
        var found = await settings.ListAsync(predicate: null, cancellationToken).ConfigureAwait(false);
        return found.Count > 0
            ? mapper.Map<CustomsSettingsDto>(found[0])
            : new CustomsSettingsDto { Channel = CustomsChannels.Local };
    }
}
