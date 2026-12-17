// <copyright file="GetBudgetOverrideQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Budgeting.Common;
using FatturaFacile.Domain.Budgeting;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Budgeting.SpendControl;

/// <summary>Handles <see cref="GetBudgetOverrideQuery"/>.</summary>
/// <param name="overrides">The overrides.</param>
/// <param name="presenter">The presenter.</param>
public sealed class GetBudgetOverrideQueryHandler(IRepository<BudgetOverride> overrides, BudgetOverridePresenter presenter)
    : IRequestHandler<GetBudgetOverrideQuery, BudgetOverrideDto>
{
    /// <inheritdoc/>
    public Task<BudgetOverrideDto> Handle(GetBudgetOverrideQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<BudgetOverrideDto> HandleCoreAsync(GetBudgetOverrideQuery request, CancellationToken cancellationToken)
    {
        var value = await overrides.GetByIdAsync(request.Id, cancellationToken).ConfigureAwait(false) ?? throw BudgetErrors.OverrideNotFound();
        return presenter.Present(value);
    }
}
