// <copyright file="DeleteDunningStrategyCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.CreditManagement.Common;
using FatturaFacile.Domain.CreditManagement;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.CreditManagement.Dunning;

/// <summary>Handles <see cref="DeleteDunningStrategyCommand"/> (Laravel "DunningStrategyService::delete"): a strategy an open case works with is kept.</summary>
/// <param name="strategies">The strategies.</param>
/// <param name="steps">The steps.</param>
/// <param name="usage">The cases that work with the strategies.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class DeleteDunningStrategyCommandHandler(
    IRepository<CreditDunningStrategy> strategies,
    IRepository<CreditDunningStep> steps,
    IDunningStrategyUsage usage,
    IUnitOfWork unitOfWork) : IRequestHandler<DeleteDunningStrategyCommand, bool>
{
    /// <inheritdoc/>
    public Task<bool> Handle(DeleteDunningStrategyCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<bool> HandleCoreAsync(DeleteDunningStrategyCommand request, CancellationToken cancellationToken)
    {
        var strategy = await strategies.GetByIdAsync(request.Id, cancellationToken).ConfigureAwait(false) ?? throw CreditManagementErrors.StrategyNotFound();
        if (await usage.HasOpenCasesAsync(strategy.Id, startedOnly: false, cancellationToken).ConfigureAwait(false))
        {
            throw CreditManagementErrors.StrategyInUse("strategy");
        }

        foreach (var step in await steps.ListAsync(s => s.StrategyId == strategy.Id, cancellationToken).ConfigureAwait(false))
        {
            steps.Remove(step);
        }

        strategies.Remove(strategy);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return true;
    }
}
