// <copyright file="ListSafetyDataSheetsQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Inventory;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Inventory.SafetySheets;

/// <summary>
/// Handles <see cref="ListSafetyDataSheetsQuery"/> (the legacy "SafetyDataSheetController::index").
/// </summary>
/// <param name="sheets">The safety data sheets.</param>
/// <param name="versions">The sheet revisions.</param>
public sealed class ListSafetyDataSheetsQueryHandler(IRepository<SafetyDataSheet> sheets, IRepository<SafetyDataSheetVersion> versions)
    : IRequestHandler<ListSafetyDataSheetsQuery, IReadOnlyList<SafetyDataSheetDto>>
{
    /// <inheritdoc/>
    public Task<IReadOnlyList<SafetyDataSheetDto>> Handle(ListSafetyDataSheetsQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<IReadOnlyList<SafetyDataSheetDto>> HandleCoreAsync(ListSafetyDataSheetsQuery request, CancellationToken cancellationToken)
    {
        var productId = request.ProductId ?? Guid.Empty;
        var found = await sheets.ListAsync(s => !request.ProductFilterRequested || s.ProductId == productId, cancellationToken).ConfigureAwait(false);
        var currentIds = found.Where(s => s.CurrentVersionId != null).Select(s => s.CurrentVersionId!.Value).Distinct().ToArray();
        var currentById = (await versions.ListAsync(v => currentIds.Contains(v.Id), cancellationToken).ConfigureAwait(false)).ToDictionary(v => v.Id);
        return
        [
            .. found
                .OrderBy(s => s.Title, StringComparer.Ordinal)
                .ThenBy(s => s.Id)
                .Select(s => SafetyDataSheetDto.From(s, s.CurrentVersionId is { } id && currentById.TryGetValue(id, out var current) ? current : null)),
        ];
    }
}
