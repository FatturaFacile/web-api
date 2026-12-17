// <copyright file="GenerateCmmsWorkOrderCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.Cmms.Common;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Cmms.Plans;

/// <summary>Handles <see cref="GenerateCmmsWorkOrderCommand"/>.</summary>
/// <param name="book">The plan reader.</param>
/// <param name="evaluator">The plan evaluator.</param>
/// <param name="raiser">Opens the work order.</param>
/// <param name="clock">The clock.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class GenerateCmmsWorkOrderCommandHandler(CmmsPlanBook book, CmmsPlanEvaluator evaluator, CmmsWorkOrderRaiser raiser, IDateTimeProvider clock, IUnitOfWork unitOfWork)
    : IRequestHandler<GenerateCmmsWorkOrderCommand, CmmsWorkOrderDto>
{
    /// <inheritdoc/>
    public Task<CmmsWorkOrderDto> Handle(GenerateCmmsWorkOrderCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<CmmsWorkOrderDto> HandleCoreAsync(GenerateCmmsWorkOrderCommand request, CancellationToken cancellationToken)
    {
        var plan = await book.RequireAsync(request.Id, cancellationToken).ConfigureAwait(false);
        if (await evaluator.HasOpenOrderAsync(plan.Id, cancellationToken).ConfigureAwait(false))
        {
            throw CmmsErrors.PlanHasOpenWorkOrder();
        }

        var key = string.Create(System.Globalization.CultureInfo.InvariantCulture, $"{CmmsWorkOrderRaiser.CycleKey(plan)}:manual:{clock.UtcNow:yyyyMMddHHmmssfff}");
        var order = await raiser.CreateAsync(plan, key, cancellationToken).ConfigureAwait(false);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return order;
    }
}
