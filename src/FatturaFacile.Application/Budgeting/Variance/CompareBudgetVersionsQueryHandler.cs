// <copyright file="CompareBudgetVersionsQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using FatturaFacile.Application.Budgeting.Common;
using FatturaFacile.Domain.Budgeting;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Budgeting.Variance;

/// <summary>Handles <see cref="CompareBudgetVersionsQuery"/>.</summary>
/// <param name="versions">The versions.</param>
/// <param name="comparer">The comparer.</param>
public sealed class CompareBudgetVersionsQueryHandler(IRepository<BudgetVersion> versions, BudgetScenarioComparer comparer)
    : IRequestHandler<CompareBudgetVersionsQuery, BudgetCompareDto>
{
    /// <inheritdoc/>
    public Task<BudgetCompareDto> Handle(CompareBudgetVersionsQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<BudgetCompareDto> HandleCoreAsync(CompareBudgetVersionsQuery request, CancellationToken cancellationToken)
    {
        var baseVersion = await versions.GetByIdAsync(request.VersionId, cancellationToken).ConfigureAwait(false) ?? throw BudgetErrors.VersionNotFound();
        var otherId = Guid.Parse(request.With!, CultureInfo.InvariantCulture);
        var other = await versions.GetByIdAsync(otherId, cancellationToken).ConfigureAwait(false) ?? throw BudgetErrors.VersionNotFound();
        var filter = request.Filter;
        return await comparer.CompareAsync(baseVersion, other, filter.Through, filter.Grouping, cancellationToken).ConfigureAwait(false);
    }
}
