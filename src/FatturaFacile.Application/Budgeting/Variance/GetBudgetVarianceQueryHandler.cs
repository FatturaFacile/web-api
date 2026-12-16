// <copyright file="GetBudgetVarianceQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Budgeting.Common;
using FatturaFacile.Domain.Budgeting;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Budgeting.Variance;

/// <summary>Handles <see cref="GetBudgetVarianceQuery"/>.</summary>
/// <param name="versions">The versions.</param>
/// <param name="reporter">The reporter.</param>
public sealed class GetBudgetVarianceQueryHandler(IRepository<BudgetVersion> versions, BudgetVarianceReporter reporter)
    : IRequestHandler<GetBudgetVarianceQuery, BudgetVarianceDto>
{
    /// <inheritdoc/>
    public Task<BudgetVarianceDto> Handle(GetBudgetVarianceQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<BudgetVarianceDto> HandleCoreAsync(GetBudgetVarianceQuery request, CancellationToken cancellationToken)
    {
        var version = await versions.GetByIdAsync(request.VersionId, cancellationToken).ConfigureAwait(false) ?? throw BudgetErrors.VersionNotFound();
        var filter = request.Filter;
        return await reporter.ReportAsync(version, filter.Through, filter.Grouping, filter.Scope, cancellationToken).ConfigureAwait(false);
    }
}
