// <copyright file="ListSafetyDataSheetVersionsQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.Inventory;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Inventory.SafetySheets;

/// <summary>
/// Handles <see cref="ListSafetyDataSheetVersionsQuery"/> (the legacy "SafetyDataSheetController::versions").
/// </summary>
/// <param name="sheets">The safety data sheets.</param>
/// <param name="versions">The sheet revisions.</param>
public sealed class ListSafetyDataSheetVersionsQueryHandler(IRepository<SafetyDataSheet> sheets, IRepository<SafetyDataSheetVersion> versions)
    : IRequestHandler<ListSafetyDataSheetVersionsQuery, IReadOnlyList<SafetyDataSheetVersionDto>>
{
    /// <inheritdoc/>
    public Task<IReadOnlyList<SafetyDataSheetVersionDto>> Handle(ListSafetyDataSheetVersionsQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<IReadOnlyList<SafetyDataSheetVersionDto>> HandleCoreAsync(ListSafetyDataSheetVersionsQuery query, CancellationToken cancellationToken)
    {
        var sheetId = query.Id;
        _ = await sheets.GetByIdAsync(sheetId, cancellationToken).ConfigureAwait(false) ?? throw EntityNotFoundException.For(nameof(SafetyDataSheet), sheetId);
        var found = await versions.ListAsync(v => v.SafetyDataSheetId == sheetId, cancellationToken).ConfigureAwait(false);
        return [.. found.OrderByDescending(v => v.VersionNumber).Select(SafetyDataSheetVersionDto.From)];
    }
}
