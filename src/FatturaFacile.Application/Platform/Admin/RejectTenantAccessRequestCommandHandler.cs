// <copyright file="RejectTenantAccessRequestCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Iam.Audit;
using MediatR;

namespace FatturaFacile.Application.Platform.Admin;

/// <summary>
/// Handles <see cref="RejectTenantAccessRequestCommand"/>.
/// </summary>
/// <param name="decider">The shared decision steps.</param>
/// <param name="outcome">The shared closing steps.</param>
public sealed class RejectTenantAccessRequestCommandHandler(TenantAccessRequestDecider decider, TenantAccessRequestOutcome outcome)
    : IRequestHandler<RejectTenantAccessRequestCommand, TenantAccessRequestDto>
{
    /// <inheritdoc/>
    public Task<TenantAccessRequestDto> Handle(RejectTenantAccessRequestCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<TenantAccessRequestDto> HandleCoreAsync(RejectTenantAccessRequestCommand command, CancellationToken cancellationToken)
    {
        var (request, account) = await decider.LoadDecidableAsync(command.RequestId, cancellationToken).ConfigureAwait(false);
        request.Reject(decider.Administrator(), command.Reason, decider.Now());
        return await outcome.CompleteAsync(request, account, SecurityAuditEvents.AccessRequestRejected, cancellationToken).ConfigureAwait(false);
    }
}
