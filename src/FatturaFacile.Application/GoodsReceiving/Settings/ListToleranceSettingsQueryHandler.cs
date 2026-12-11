// <copyright file="ListToleranceSettingsQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.GoodsReceiving.Common;
using FatturaFacile.Domain.GoodsReceiving;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.GoodsReceiving.Settings;

/// <summary>
/// Handles <see cref="ListToleranceSettingsQuery"/> (Laravel "GoodsReceivingSettingsService::tolerances").
/// </summary>
/// <param name="settings">The tolerance settings.</param>
/// <param name="resolver">The tolerance resolver.</param>
/// <param name="scopes">The scope labels.</param>
public sealed class ListToleranceSettingsQueryHandler(
    IRepository<GoodsReceivingToleranceSetting> settings,
    ToleranceResolver resolver,
    ScopeDirectory scopes) : IRequestHandler<ListToleranceSettingsQuery, ToleranceSettingsResult>
{
    /// <inheritdoc/>
    public Task<ToleranceSettingsResult> Handle(ListToleranceSettingsQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(cancellationToken);
    }

    private async Task<ToleranceSettingsResult> HandleCoreAsync(CancellationToken cancellationToken)
    {
        var rows = (await settings.ListAsync(predicate: null, cancellationToken).ConfigureAwait(false))
            .OrderBy(s => s.ScopeType, StringComparer.Ordinal)
            .ThenBy(s => s.CreatedAt)
            .ToList();
        var labels = await scopes.LabelsAsync([.. rows.Select(s => (s.ScopeType, s.ScopeId))], cancellationToken).ConfigureAwait(false);
        IReadOnlyList<ToleranceSettingDto> items = [.. rows.Select(s => SaveToleranceSettingCommandHandler.Present(s, labels))];
        var fallback = await resolver.DefaultAsync(cancellationToken).ConfigureAwait(false);
        return new ToleranceSettingsResult(items, new EffectiveToleranceDto(fallback.Over, fallback.Under, fallback.Mode, fallback.Source));
    }
}
