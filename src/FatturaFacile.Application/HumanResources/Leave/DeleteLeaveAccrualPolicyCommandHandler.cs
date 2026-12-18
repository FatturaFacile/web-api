// <copyright file="DeleteLeaveAccrualPolicyCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.HumanResources.Common;
using FatturaFacile.Domain.HumanResources;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.HumanResources.Leave;

/// <summary>Handles <see cref="DeleteLeaveAccrualPolicyCommand"/>.</summary>
/// <param name="policies">The policies.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class DeleteLeaveAccrualPolicyCommandHandler(IRepository<LeaveAccrualPolicy> policies, IUnitOfWork unitOfWork) : IRequestHandler<DeleteLeaveAccrualPolicyCommand, Unit>
{
    /// <inheritdoc/>
    public Task<Unit> Handle(DeleteLeaveAccrualPolicyCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<Unit> HandleCoreAsync(DeleteLeaveAccrualPolicyCommand request, CancellationToken cancellationToken)
    {
        var policy = await policies.GetByIdAsync(request.Id, cancellationToken).ConfigureAwait(false) ?? throw HrErrors.LeavePolicyNotFound();
        policies.Remove(policy);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return Unit.Value;
    }
}
