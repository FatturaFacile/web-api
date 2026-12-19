// <copyright file="DecideApprovalStepCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.LeaveManagement;

/// <summary>Handles <see cref="DecideApprovalStepCommand"/>.</summary>
/// <param name="book">The request book.</param>
/// <param name="desk">The approval desk.</param>
/// <param name="views">The request views.</param>
/// <param name="actors">The actors.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class DecideApprovalStepCommandHandler(LmRequestBook book, LmApprovalDesk desk, LmRequestViews views, LmActors actors, IUnitOfWork unitOfWork)
    : IRequestHandler<DecideApprovalStepCommand, LmRequestDto>
{
    /// <inheritdoc/>
    public Task<LmRequestDto> Handle(DecideApprovalStepCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<LmRequestDto> HandleCoreAsync(DecideApprovalStepCommand command, CancellationToken cancellationToken)
    {
        var me = actors.RequireUserId();
        var leave = await book.RequestAsync(command.Id, cancellationToken).ConfigureAwait(false);
        var approve = string.Equals(command.Decision, DecideApprovalStepCommandValidator.Approve, StringComparison.Ordinal);
        await desk.DecideAsync(leave, me, approve, command.Comment, cancellationToken).ConfigureAwait(false);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return await views.ViewAsync(leave, cancellationToken).ConfigureAwait(false);
    }
}
