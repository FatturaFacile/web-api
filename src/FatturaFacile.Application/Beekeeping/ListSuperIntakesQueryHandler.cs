// <copyright file="ListSuperIntakesQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Beekeeping;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Beekeeping;

/// <summary>
/// Handles <see cref="ListSuperIntakesQuery"/>.
/// </summary>
/// <param name="intakes">The intakes.</param>
public sealed class ListSuperIntakesQueryHandler(IRepository<SuperIntake> intakes)
    : IRequestHandler<ListSuperIntakesQuery, IReadOnlyList<SuperIntakeDto>>
{
    /// <inheritdoc/>
    public Task<IReadOnlyList<SuperIntakeDto>> Handle(ListSuperIntakesQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<IReadOnlyList<SuperIntakeDto>> HandleCoreAsync(ListSuperIntakesQuery request, CancellationToken cancellationToken)
    {
        var pendingOnly = request.PendingOnly;
        var rows = await intakes.ListAsync(i => !pendingOnly || i.ExtractionBatchId == null, cancellationToken).ConfigureAwait(false);
        return [.. rows.OrderByDescending(i => i.HarvestedOn).ThenByDescending(i => i.Id).Select(HoneyViews.ToIntakeView)];
    }
}
