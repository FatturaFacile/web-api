// <copyright file="GetDunningStrategyQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.CreditManagement.Common;
using FatturaFacile.Domain.CreditManagement;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.CreditManagement.Dunning;

/// <summary>Handles <see cref="GetDunningStrategyQuery"/>.</summary>
/// <param name="strategies">The strategies.</param>
/// <param name="presenter">The answer builder.</param>
public sealed class GetDunningStrategyQueryHandler(IRepository<CreditDunningStrategy> strategies, DunningStrategyPresenter presenter)
    : IRequestHandler<GetDunningStrategyQuery, DunningStrategyDto>
{
    /// <inheritdoc/>
    public Task<DunningStrategyDto> Handle(GetDunningStrategyQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<DunningStrategyDto> HandleCoreAsync(GetDunningStrategyQuery request, CancellationToken cancellationToken)
    {
        var strategy = await strategies.GetByIdAsync(request.Id, cancellationToken).ConfigureAwait(false) ?? throw CreditManagementErrors.StrategyNotFound();
        return await presenter.PresentAsync(strategy, cancellationToken).ConfigureAwait(false);
    }
}
