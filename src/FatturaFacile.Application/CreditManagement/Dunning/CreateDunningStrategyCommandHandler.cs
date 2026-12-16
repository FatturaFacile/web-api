// <copyright file="CreateDunningStrategyCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.CreditManagement;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.CreditManagement.Dunning;

/// <summary>
/// Handles <see cref="CreateDunningStrategyCommand"/> (Laravel "DunningStrategyService::create"): the first strategy of a company
/// is its default, and a strategy marked as default takes the mark from the previous one.
/// </summary>
/// <param name="strategies">The strategies.</param>
/// <param name="steps">The steps.</param>
/// <param name="defaults">The default keeper.</param>
/// <param name="unitOfWork">The unit of work.</param>
/// <param name="presenter">The answer builder.</param>
public sealed class CreateDunningStrategyCommandHandler(
    IRepository<CreditDunningStrategy> strategies,
    IRepository<CreditDunningStep> steps,
    DunningDefaultKeeper defaults,
    IUnitOfWork unitOfWork,
    DunningStrategyPresenter presenter) : IRequestHandler<CreateDunningStrategyCommand, DunningStrategyDto>
{
    /// <inheritdoc/>
    public Task<DunningStrategyDto> Handle(CreateDunningStrategyCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<DunningStrategyDto> HandleCoreAsync(CreateDunningStrategyCommand request, CancellationToken cancellationToken)
    {
        var input = request.Steps.Value!;
        DunningStrategyRules.EnsureOrdered(input);
        var isFirst = !await strategies.AnyAsync(_ => true, cancellationToken).ConfigureAwait(false);
        var isDefault = isFirst || request.IsDefault.Value == true;
        if (isDefault)
        {
            await defaults.ClearAsync(exceptId: null, cancellationToken).ConfigureAwait(false);
        }

        var strategy = new CreditDunningStrategy
        {
            Name = request.Name.Value!,
            Description = request.Description.Value,
            IsDefault = isDefault,
            IsActive = request.IsActive.Value ?? true,
        };
        await strategies.AddAsync(strategy, cancellationToken).ConfigureAwait(false);
        foreach (var step in DunningStrategyRules.BuildSteps(strategy, input))
        {
            await steps.AddAsync(step, cancellationToken).ConfigureAwait(false);
        }

        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return await presenter.PresentAsync(strategy, cancellationToken).ConfigureAwait(false);
    }
}
