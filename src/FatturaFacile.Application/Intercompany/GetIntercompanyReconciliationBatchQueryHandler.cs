// <copyright file="GetIntercompanyReconciliationBatchQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Intercompany;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Intercompany;

/// <summary>
/// Handles <see cref="GetIntercompanyReconciliationBatchQuery"/>.
/// </summary>
/// <param name="access">The reconciliation access.</param>
/// <param name="items">The items.</param>
/// <param name="presenter">The presenter.</param>
public sealed class GetIntercompanyReconciliationBatchQueryHandler(
    IntercompanyReconciliationAccess access,
    IRepository<IntercompanyReconciliationItem> items,
    IntercompanyReconciliationPresenter presenter)
    : IRequestHandler<GetIntercompanyReconciliationBatchQuery, IntercompanyReconciliationBatchDto>
{
    /// <inheritdoc />
    public Task<IntercompanyReconciliationBatchDto> Handle(GetIntercompanyReconciliationBatchQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private static bool Matches(GetIntercompanyReconciliationBatchQuery request, IntercompanyReconciliationItem item) =>
        Matches(request.AnomalyType, item.AnomalyType) && Matches(request.Status, item.Status)
        && Matches(request.EntityATenantId, item.EntityATenantId) && Matches(request.EntityBTenantId, item.EntityBTenantId);

    private static bool Matches(string? filter, string value) => filter is null || string.Equals(filter, value, StringComparison.Ordinal);

    private static bool Matches(Guid? filter, Guid value) => filter is null || filter == value;

    private async Task<IntercompanyReconciliationBatchDto> HandleCoreAsync(GetIntercompanyReconciliationBatchQuery request, CancellationToken cancellationToken)
    {
        var batch = await access.BatchAsync(request.Id, cancellationToken).ConfigureAwait(false);
        var rows = await items.ListAsync(i => i.BatchId == batch.Id, cancellationToken).ConfigureAwait(false);
        var filtered = rows
            .Where(i => Matches(request, i))
            .OrderBy(i => i.EntityATenantId)
            .ThenBy(i => i.ADocumentDate)
            .ThenBy(i => i.Id)
            .ToList();
        var dto = await presenter.BatchAsync(batch, cancellationToken).ConfigureAwait(false);
        return dto with { Items = await presenter.ItemsAsync(filtered, cancellationToken).ConfigureAwait(false) };
    }
}
