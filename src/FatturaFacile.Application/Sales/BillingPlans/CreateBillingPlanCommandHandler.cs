// <copyright file="CreateBillingPlanCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Sales.BillingPlans;

/// <summary>
/// Handles <see cref="CreateBillingPlanCommand"/>.
/// </summary>
/// <param name="builder">The billing plan builder.</param>
/// <param name="assembler">The DTO assembler.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class CreateBillingPlanCommandHandler(BillingPlanBuilder builder, BillingPlanAssembler assembler, IUnitOfWork unitOfWork)
    : IRequestHandler<CreateBillingPlanCommand, BillingPlanDto>
{
    /// <inheritdoc />
    public Task<BillingPlanDto> Handle(CreateBillingPlanCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<BillingPlanDto> HandleCoreAsync(CreateBillingPlanCommand request, CancellationToken cancellationToken)
    {
        var (plan, items) = await builder.BuildAsync(request.SalesOrderId.Value!.Value, request.Items.Value!, cancellationToken).ConfigureAwait(false);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return assembler.Assemble(plan, items);
    }
}
