// <copyright file="ListReasonCodesQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.Returns.Settings;

/// <summary>
/// Handles <see cref="ListReasonCodesQuery"/> (Laravel "SettingsController::reasons").
/// </summary>
/// <param name="reader">The settings reader.</param>
public sealed class ListReasonCodesQueryHandler(ReturnsSettingsReader reader) : IRequestHandler<ListReasonCodesQuery, IReadOnlyList<ReasonCodeDto>>
{
    /// <inheritdoc/>
    public Task<IReadOnlyList<ReasonCodeDto>> Handle(ListReasonCodesQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<IReadOnlyList<ReasonCodeDto>> HandleCoreAsync(ListReasonCodesQuery request, CancellationToken cancellationToken)
    {
        var rows = await reader.ReasonsAsync(request.ActiveOnly, cancellationToken).ConfigureAwait(false);
        return [.. rows.Select(ReasonCodeDto.From)];
    }
}
