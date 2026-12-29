// <copyright file="AssignChildcareChildFeeCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using AutoMapper;
using FatturaFacile.Domain.Childcare;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Childcare;

/// <summary>Handles <see cref="AssignChildcareChildFeeCommand"/>.</summary>
/// <param name="gate">The areas of the module.</param>
/// <param name="children">The children.</param>
/// <param name="feePlans">The fee plans.</param>
/// <param name="childFees">The assignments.</param>
/// <param name="unitOfWork">The unit of work.</param>
/// <param name="mapper">The mapper.</param>
public sealed class AssignChildcareChildFeeCommandHandler(
    ChildcareAccessGate gate,
    IRepository<ChildcareChild> children,
    IRepository<ChildcareFeePlan> feePlans,
    IRepository<ChildcareChildFee> childFees,
    IUnitOfWork unitOfWork,
    IMapper mapper)
    : IRequestHandler<AssignChildcareChildFeeCommand, ChildcareChildFeeDto>
{
    /// <inheritdoc/>
    public Task<ChildcareChildFeeDto> Handle(AssignChildcareChildFeeCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<ChildcareChildFeeDto> HandleCoreAsync(AssignChildcareChildFeeCommand request, CancellationToken cancellationToken)
    {
        await gate.RequireBillingAsync(cancellationToken).ConfigureAwait(false);
        if (!await children.AnyAsync(c => c.Id == request.ChildId, cancellationToken).ConfigureAwait(false))
        {
            throw ChildcareErrors.NotFound();
        }

        var feePlanId = request.FeePlanId!.Value;
        if (!await feePlans.AnyAsync(p => p.Id == feePlanId, cancellationToken).ConfigureAwait(false))
        {
            throw ChildcareErrors.UnknownReference("fee_plan_id");
        }

        var fee = new ChildcareChildFee { ChildId = request.ChildId, FeePlanId = feePlanId, ValidFrom = request.ValidFrom!.Value, ValidTo = request.ValidTo };
        await childFees.AddAsync(fee, cancellationToken).ConfigureAwait(false);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return mapper.Map<ChildcareChildFeeDto>(fee);
    }
}
