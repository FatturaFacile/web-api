// <copyright file="GetCustomFieldRecordQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.CustomFields;

/// <summary>Handles <see cref="GetCustomFieldRecordQuery"/>.</summary>
/// <param name="records">The records.</param>
/// <param name="store">The values.</param>
/// <param name="layouts">The active definitions.</param>
/// <param name="presenter">The presenter.</param>
public sealed class GetCustomFieldRecordQueryHandler(
    CustomFieldRecords records,
    CustomFieldValueStore store,
    CustomFieldLayouts layouts,
    CustomFieldPresenter presenter) : IRequestHandler<GetCustomFieldRecordQuery, CustomFieldRecordDto>
{
    /// <inheritdoc/>
    public Task<CustomFieldRecordDto> Handle(GetCustomFieldRecordQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<CustomFieldRecordDto> HandleCoreAsync(GetCustomFieldRecordQuery request, CancellationToken cancellationToken)
    {
        var record = await records.GetAsync(request.Entity, request.Id, cancellationToken).ConfigureAwait(false);
        var values = await store.LoadAsync(request.Entity, [record.Id], cancellationToken).ConfigureAwait(false);
        var definitions = await layouts.ActiveAsync(request.Entity, cancellationToken).ConfigureAwait(false);
        return await presenter.PresentAsync(definitions, values(record.Id), cancellationToken).ConfigureAwait(false);
    }
}
