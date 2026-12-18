// <copyright file="CreateLeaveAccrualPolicyCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.HumanResources;
using MediatR;

namespace FatturaFacile.Application.HumanResources.Leave;

/// <summary>Handles <see cref="CreateLeaveAccrualPolicyCommand"/>.</summary>
/// <param name="writer">The policy writer.</param>
public sealed class CreateLeaveAccrualPolicyCommandHandler(LeaveAccrualPolicyWriter writer) : IRequestHandler<CreateLeaveAccrualPolicyCommand, LeaveAccrualPolicyDto>
{
    /// <inheritdoc/>
    public Task<LeaveAccrualPolicyDto> Handle(CreateLeaveAccrualPolicyCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return writer.SaveAsync(new LeaveAccrualPolicy(), request, creating: true, cancellationToken);
    }
}
