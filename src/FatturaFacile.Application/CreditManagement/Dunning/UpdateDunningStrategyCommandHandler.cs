// <copyright file="UpdateDunningStrategyCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.CreditManagement.Common;
using FatturaFacile.Domain.CreditManagement;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.CreditManagement.Dunning;

/// <summary>
/// Handles <see cref="UpdateDunningStrategyCommand"/> (Laravel "DunningStrategyService::update"): steps cannot be replaced while an
/// open case already ran some of them, and the default strategy cannot be unmarked, another one takes the mark instead.
/// </summary>
/// <param name="strategies">The strategies.</param>
/// <param name="steps">The steps.</param>
/// <param name="defaults">The default keeper.</param>
/// <param name="usage">The cases that work with the strategies.</param>
/// <param name="unitOfWork">The unit of work.</param>
/// <param name="presenter">The answer builder.</param>
public sealed class UpdateDunningStrategyCommandHandler(
    IRepository<CreditDunningStrategy> strategies,
    IRepository<CreditDunningStep> steps,
    DunningDefaultKeeper defaults,
    IDunningStrategyUsage usage,
    IUnitOfWork unitOfWork,
    DunningStrategyPresenter presenter) : IRequestHandler<UpdateDunningStrategyCommand, DunningStrategyDto>
{
    /// <inheritdoc/>
    public Task<DunningStrategyDto> Handle(UpdateDunningStrategyCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<DunningStrategyDto> HandleCoreAsync(UpdateDunningStrategyCommand request, CancellationToken cancellationToken)
    {
        var strategy = await strategies.GetByIdAsync(request.Id, cancellationToken).ConfigureAwait(false) ?? throw CreditManagementErrors.StrategyNotFound();
        var input = request.Steps.Value;
        if (input is not null)
        {
            DunningStrategyRules.EnsureOrdered(input);
            if (await usage.HasOpenCasesAsync(strategy.Id, startedOnly: true, cancellationToken).ConfigureAwait(false))
            {
                throw CreditManagementErrors.StrategyInUse("steps");
            }
        }

        if (request.IsDefault.Value == false && strategy.IsDefault)
        {
            throw CreditManagementErrors.StrategyDefaultRequired();
        }

        if (request.IsDefault.Value == true)
        {
            await defaults.ClearAsync(strategy.Id, cancellationToken).ConfigureAwait(false);
        }

        strategy.Name = request.Name.Value ?? strategy.Name;
        strategy.Description = request.Description.HasValue ? request.Description.Value : strategy.Description;
        strategy.IsDefault = request.IsDefault.Value ?? strategy.IsDefault;
        strategy.IsActive = request.IsActive.Value ?? strategy.IsActive;
        strategies.Update(strategy);
        if (input is not null)
        {
            foreach (var old in await steps.ListAsync(s => s.StrategyId == strategy.Id, cancellationToken).ConfigureAwait(false))
            {
                steps.Remove(old);
            }

            foreach (var step in DunningStrategyRules.BuildSteps(strategy, input))
            {
                await steps.AddAsync(step, cancellationToken).ConfigureAwait(false);
            }
        }

        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return await presenter.PresentAsync(strategy, cancellationToken).ConfigureAwait(false);
    }
}
