// <copyright file="GetBudgetVersionQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Budgeting.Common;
using FatturaFacile.Domain.Budgeting;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Budgeting.Versions;

/// <summary>Handles <see cref="GetBudgetVersionQuery"/>.</summary>
/// <param name="versions">The versions.</param>
/// <param name="presenter">The presenter.</param>
public sealed class GetBudgetVersionQueryHandler(IRepository<BudgetVersion> versions, BudgetVersionPresenter presenter)
    : IRequestHandler<GetBudgetVersionQuery, BudgetVersionDto>
{
    /// <inheritdoc/>
    public Task<BudgetVersionDto> Handle(GetBudgetVersionQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<BudgetVersionDto> HandleCoreAsync(GetBudgetVersionQuery request, CancellationToken cancellationToken)
    {
        var version = await versions.GetByIdAsync(request.Id, cancellationToken).ConfigureAwait(false) ?? throw BudgetErrors.VersionNotFound();
        return await presenter.OneAsync(version, withApprovals: true, cancellationToken).ConfigureAwait(false);
    }
}
