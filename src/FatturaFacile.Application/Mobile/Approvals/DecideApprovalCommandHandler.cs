// <copyright file="DecideApprovalCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.Exceptions;
using FatturaFacile.Application.Mobile.Common;
using FatturaFacile.Application.Mobile.Devices;
using FatturaFacile.Domain.Exceptions;
using MediatR;

namespace FatturaFacile.Application.Mobile.Approvals;

/// <summary>
/// Handles <see cref="DecideApprovalCommand"/> (Laravel "ExecuteQuickApprovalFromPushAction"): a request without a registered device
/// is a 428, an unknown step a 404, a user who may not decide it a 403 and a step that cannot be decided any more a 409.
/// </summary>
/// <param name="resolver">The resolver of the current device.</param>
/// <param name="approvals">The approval workflow gateway.</param>
/// <param name="user">The signed-in user.</param>
/// <param name="current">What the request says about the device.</param>
public sealed class DecideApprovalCommandHandler(CurrentDeviceResolver resolver, IMobileApprovalGateway approvals, ICurrentUserService user, ICurrentDevice current)
    : IRequestHandler<DecideApprovalCommand, MobileApprovalOutcome>
{
    /// <inheritdoc/>
    public Task<MobileApprovalOutcome> Handle(DecideApprovalCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<MobileApprovalOutcome> HandleCoreAsync(DecideApprovalCommand request, CancellationToken cancellationToken)
    {
        var userId = user.UserId ?? throw new UnauthenticatedException();
        var device = await resolver.RequireAsync("Quick approvals require a registered device.", cancellationToken).ConfigureAwait(false);
        var decision = new MobileApprovalDecision(userId, request.StepId, request.Decision!, request.Comment, request.IdempotencyKey, current.IpAddress, $"mobile:{device.Platform}:{device.DeviceId}");
        return await approvals.DecideAsync(decision, cancellationToken).ConfigureAwait(false) ?? throw EntityNotFoundException.For("workflow_instance_step", request.StepId);
    }
}
