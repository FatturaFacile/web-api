// <copyright file="UpdateLeaveAccrualPolicyCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.HumanResources.Common;
using FatturaFacile.Domain.HumanResources;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.HumanResources.Leave;

/// <summary>Handles <see cref="UpdateLeaveAccrualPolicyCommand"/>.</summary>
/// <param name="policies">The policies.</param>
/// <param name="writer">The policy writer.</param>
public sealed class UpdateLeaveAccrualPolicyCommandHandler(IRepository<LeaveAccrualPolicy> policies, LeaveAccrualPolicyWriter writer) : IRequestHandler<UpdateLeaveAccrualPolicyCommand, LeaveAccrualPolicyDto>
{
    /// <inheritdoc/>
    public Task<LeaveAccrualPolicyDto> Handle(UpdateLeaveAccrualPolicyCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<LeaveAccrualPolicyDto> HandleCoreAsync(UpdateLeaveAccrualPolicyCommand request, CancellationToken cancellationToken)
    {
        var policy = await policies.GetByIdAsync(request.Id, cancellationToken).ConfigureAwait(false) ?? throw HrErrors.LeavePolicyNotFound();
        return await writer.SaveAsync(policy, request, creating: false, cancellationToken).ConfigureAwait(false);
    }
}
