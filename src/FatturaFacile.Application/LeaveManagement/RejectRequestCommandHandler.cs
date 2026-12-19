// <copyright file="RejectRequestCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.LeaveManagement;

/// <summary>Handles <see cref="RejectRequestCommand"/>.</summary>
/// <param name="book">The request book.</param>
/// <param name="desk">The approval desk.</param>
/// <param name="views">The request views.</param>
/// <param name="secrets">The protector of the sensitive fields.</param>
/// <param name="actors">The actors.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class RejectRequestCommandHandler(LmRequestBook book, LmApprovalDesk desk, LmRequestViews views, LmSecrets secrets, LmActors actors, IUnitOfWork unitOfWork)
    : IRequestHandler<RejectRequestCommand, LmRequestDto>
{
    private const string DefaultReason = "Rejected";

    /// <inheritdoc/>
    public Task<LmRequestDto> Handle(RejectRequestCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<LmRequestDto> HandleCoreAsync(RejectRequestCommand command, CancellationToken cancellationToken)
    {
        var leave = await book.RequestAsync(command.Id, cancellationToken).ConfigureAwait(false);
        if (!await actors.CanDecideAsync(cancellationToken).ConfigureAwait(false))
        {
            throw LmErrors.Forbidden();
        }

        var me = actors.RequireUserId();
        var reason = string.IsNullOrWhiteSpace(command.Reason) ? DefaultReason : command.Reason;
        if (await desk.HasStepsAsync(leave, cancellationToken).ConfigureAwait(false))
        {
            await desk.DecideAsync(leave, me, approve: false, reason, cancellationToken).ConfigureAwait(false);
        }
        else
        {
            await book.RejectAsync(leave, secrets.Protect(reason)!, cancellationToken).ConfigureAwait(false);
        }

        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return await views.ViewAsync(leave, cancellationToken).ConfigureAwait(false);
    }
}
