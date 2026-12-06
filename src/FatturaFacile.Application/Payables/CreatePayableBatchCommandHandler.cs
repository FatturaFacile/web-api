// <copyright file="CreatePayableBatchCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Payables;

/// <summary>
/// Prepares a draft payment run and reserves its items (Laravel "PaymentRunService::create").
/// </summary>
/// <param name="resolver">The criteria resolver.</param>
/// <param name="planner">The batch planner.</param>
/// <param name="writer">The run writer.</param>
/// <param name="presenter">The batch presenter.</param>
/// <param name="currentUser">The current user.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class CreatePayableBatchCommandHandler(
    PayableBatchCriteriaResolver resolver,
    PayableBatchPlanner planner,
    PaymentRunWriter writer,
    PayableBatchPresenter presenter,
    ICurrentUserService currentUser,
    IUnitOfWork unitOfWork)
    : IRequestHandler<CreatePayableBatchCommand, PayableBatchDto>
{
    /// <inheritdoc />
    public Task<PayableBatchDto> Handle(CreatePayableBatchCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<PayableBatchDto> HandleCoreAsync(CreatePayableBatchCommand request, CancellationToken cancellationToken)
    {
        var criteria = await resolver.ResolveAsync(request.Criteria, cancellationToken).ConfigureAwait(false);
        var plan = await planner.PlanNewRunAsync(criteria, cancellationToken).ConfigureAwait(false);
        if (plan.Items.Count == 0)
        {
            throw PayableErrors.NoItems();
        }

        var run = await writer.CreateAsync(criteria, plan, currentUser.UserId, cancellationToken).ConfigureAwait(false);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return await presenter.ToDtoAsync(run, cancellationToken).ConfigureAwait(false);
    }
}
