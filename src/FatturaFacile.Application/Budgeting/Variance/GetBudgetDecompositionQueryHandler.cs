// <copyright file="GetBudgetDecompositionQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Budgeting.Common;
using FatturaFacile.Domain.Budgeting;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Budgeting.Variance;

/// <summary>Handles <see cref="GetBudgetDecompositionQuery"/>.</summary>
/// <param name="versions">The versions.</param>
/// <param name="analyzer">The analyzer.</param>
public sealed class GetBudgetDecompositionQueryHandler(IRepository<BudgetVersion> versions, BudgetVolumeAnalyzer analyzer)
    : IRequestHandler<GetBudgetDecompositionQuery, BudgetVolumeVarianceDto>
{
    /// <inheritdoc/>
    public Task<BudgetVolumeVarianceDto> Handle(GetBudgetDecompositionQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<BudgetVolumeVarianceDto> HandleCoreAsync(GetBudgetDecompositionQuery request, CancellationToken cancellationToken)
    {
        var version = await versions.GetByIdAsync(request.VersionId, cancellationToken).ConfigureAwait(false) ?? throw BudgetErrors.VersionNotFound();
        var filter = request.Filter;
        return await analyzer.DecomposeAsync(version, filter.Through, filter.Grouping, filter.Scope, cancellationToken).ConfigureAwait(false);
    }
}
