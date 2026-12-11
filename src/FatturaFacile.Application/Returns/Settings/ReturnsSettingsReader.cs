// <copyright file="ReturnsSettingsReader.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Returns.Common;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.Returns;

namespace FatturaFacile.Application.Returns.Settings;

/// <summary>
/// Builds the settings view and lists the reason codes of the active company.
/// </summary>
/// <param name="provider">The settings provider.</param>
/// <param name="reasons">The reason codes.</param>
public sealed class ReturnsSettingsReader(ReturnsSettingsProvider provider, IRepository<ReturnReasonCode> reasons)
{
    /// <summary>
    /// Lists the reason codes by code.
    /// </summary>
    /// <param name="activeOnly">Whether only the codes a new return can use are listed.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The reason codes.</returns>
    public Task<IReadOnlyList<ReturnReasonCode>> ReasonsAsync(bool activeOnly, CancellationToken cancellationToken) =>
        ReasonsCoreAsync(activeOnly, cancellationToken);

    /// <summary>
    /// Builds the view of the settings.
    /// </summary>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The return window and the reason codes.</returns>
    public Task<ReturnsSettingsDto> PayloadAsync(CancellationToken cancellationToken) => PayloadCoreAsync(cancellationToken);

    private async Task<IReadOnlyList<ReturnReasonCode>> ReasonsCoreAsync(bool activeOnly, CancellationToken cancellationToken)
    {
        _ = await provider.EnsureAsync(cancellationToken).ConfigureAwait(false);
        var rows = await reasons.ListAsync(activeOnly ? r => r.IsActive : null, cancellationToken).ConfigureAwait(false);
        return [.. rows.OrderBy(r => r.Code, StringComparer.Ordinal)];
    }

    private async Task<ReturnsSettingsDto> PayloadCoreAsync(CancellationToken cancellationToken)
    {
        var setting = await provider.EnsureAsync(cancellationToken).ConfigureAwait(false);
        var rows = await ReasonsCoreAsync(activeOnly: false, cancellationToken).ConfigureAwait(false);
        return new ReturnsSettingsDto(setting.ReturnWindowDays, [.. rows.Select(ReasonCodeDto.From)]);
    }
}
