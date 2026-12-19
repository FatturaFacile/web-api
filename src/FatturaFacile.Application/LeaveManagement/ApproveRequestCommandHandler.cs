// <copyright file="ApproveRequestCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.LeaveManagement;

/// <summary>Handles <see cref="ApproveRequestCommand"/>.</summary>
/// <param name="book">The request book.</param>
/// <param name="desk">The approval desk.</param>
/// <param name="views">The request views.</param>
/// <param name="actors">The actors.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class ApproveRequestCommandHandler(LmRequestBook book, LmApprovalDesk desk, LmRequestViews views, LmActors actors, IUnitOfWork unitOfWork)
    : IRequestHandler<ApproveRequestCommand, LmRequestDto>
{
    /// <inheritdoc/>
    public Task<LmRequestDto> Handle(ApproveRequestCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<LmRequestDto> HandleCoreAsync(ApproveRequestCommand command, CancellationToken cancellationToken)
    {
        var leave = await book.RequestAsync(command.Id, cancellationToken).ConfigureAwait(false);
        if (!await actors.CanDecideAsync(cancellationToken).ConfigureAwait(false))
        {
            throw LmErrors.Forbidden();
        }

        var me = actors.RequireUserId();
        if (await desk.HasStepsAsync(leave, cancellationToken).ConfigureAwait(false))
        {
            await desk.DecideAsync(leave, me, approve: true, comment: null, cancellationToken).ConfigureAwait(false);
        }
        else
        {
            await book.ApproveAsync(leave, me, cancellationToken).ConfigureAwait(false);
        }

        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return await views.ViewAsync(leave, cancellationToken).ConfigureAwait(false);
    }
}
