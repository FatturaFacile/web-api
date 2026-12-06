// <copyright file="CreatePaymentRunCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Payables;

/// <summary>
/// Prepares a draft payment run and reserves its items (Laravel "PaymentRunService::create").
/// </summary>
/// <param name="planner">The batch planner.</param>
/// <param name="writer">The run writer.</param>
/// <param name="presenter">The run presenter.</param>
/// <param name="currentUser">The current user.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class CreatePaymentRunCommandHandler(
    PayableBatchPlanner planner,
    PaymentRunWriter writer,
    PaymentRunPresenter presenter,
    ICurrentUserService currentUser,
    IUnitOfWork unitOfWork)
    : IRequestHandler<CreatePaymentRunCommand, PaymentRunDto>
{
    /// <inheritdoc />
    public Task<PaymentRunDto> Handle(CreatePaymentRunCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<PaymentRunDto> HandleCoreAsync(CreatePaymentRunCommand request, CancellationToken cancellationToken)
    {
        var criteria = request.Criteria.ToCriteria();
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
