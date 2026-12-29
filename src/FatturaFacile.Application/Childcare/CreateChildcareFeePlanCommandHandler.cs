// <copyright file="CreateChildcareFeePlanCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using AutoMapper;
using FatturaFacile.Domain.Childcare;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Childcare;

/// <summary>Handles <see cref="CreateChildcareFeePlanCommand"/>.</summary>
/// <param name="gate">The areas of the module.</param>
/// <param name="feePlans">The fee plans.</param>
/// <param name="unitOfWork">The unit of work.</param>
/// <param name="mapper">The mapper.</param>
public sealed class CreateChildcareFeePlanCommandHandler(
    ChildcareAccessGate gate,
    IRepository<ChildcareFeePlan> feePlans,
    IUnitOfWork unitOfWork,
    IMapper mapper)
    : IRequestHandler<CreateChildcareFeePlanCommand, ChildcareFeePlanDto>
{
    /// <inheritdoc/>
    public Task<ChildcareFeePlanDto> Handle(CreateChildcareFeePlanCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<ChildcareFeePlanDto> HandleCoreAsync(CreateChildcareFeePlanCommand request, CancellationToken cancellationToken)
    {
        await gate.RequireBillingAsync(cancellationToken).ConfigureAwait(false);
        var plan = new ChildcareFeePlan
        {
            Name = request.Name!.Trim(),
            Basis = request.Basis!,
            Amount = request.Amount!.Value,
            MealAmount = request.MealAmount ?? 0,
            TaxRate = request.TaxRate!.Value,
            Currency = request.Currency!.ToUpperInvariant(),
        };
        await feePlans.AddAsync(plan, cancellationToken).ConfigureAwait(false);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return mapper.Map<ChildcareFeePlanDto>(plan);
    }
}
