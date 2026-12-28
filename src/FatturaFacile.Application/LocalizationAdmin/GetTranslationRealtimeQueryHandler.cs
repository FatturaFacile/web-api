// <copyright file="GetTranslationRealtimeQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Realtime;
using MediatR;

namespace FatturaFacile.Application.LocalizationAdmin;

/// <summary>Handles <see cref="GetTranslationRealtimeQuery"/>.</summary>
/// <param name="access">The caller.</param>
public sealed class GetTranslationRealtimeQueryHandler(LocalizationAccess access) : IRequestHandler<GetTranslationRealtimeQuery, TranslationRealtimeDto>
{
    /// <summary>The path of the SignalR hub.</summary>
    public const string HubPath = "/api/v1/realtime";

    /// <inheritdoc/>
    public Task<TranslationRealtimeDto> Handle(GetTranslationRealtimeQuery request, CancellationToken cancellationToken) =>
        Task.FromResult(new TranslationRealtimeDto(Enabled: true, HubPath, RealtimeGroups.Tenant(access.GetTenantId()), RealtimeEventNames.TranslationsUpdated));
}
