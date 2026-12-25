// <copyright file="GetIntercompanySettingsQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using AutoMapper;
using MediatR;

namespace FatturaFacile.Application.Intercompany;

/// <summary>
/// Handles <see cref="GetIntercompanySettingsQuery"/>.
/// </summary>
/// <param name="scope">The group access.</param>
/// <param name="settings">The settings.</param>
/// <param name="mapper">The mapper.</param>
public sealed class GetIntercompanySettingsQueryHandler(
    IntercompanyGroupScope scope,
    IntercompanySettingsStore settings,
    IMapper mapper)
    : IRequestHandler<GetIntercompanySettingsQuery, IntercompanySettingsDto>
{
    /// <inheritdoc />
    public Task<IntercompanySettingsDto> Handle(GetIntercompanySettingsQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<IntercompanySettingsDto> HandleCoreAsync(GetIntercompanySettingsQuery request, CancellationToken cancellationToken)
    {
        var group = await scope.GetAsync(request.GroupId, cancellationToken).ConfigureAwait(false);
        return mapper.Map<IntercompanySettingsDto>(await settings.ForGroupAsync(group, cancellationToken).ConfigureAwait(false));
    }
}
