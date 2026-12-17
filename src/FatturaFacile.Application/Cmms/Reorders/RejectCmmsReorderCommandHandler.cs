// <copyright file="RejectCmmsReorderCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.Cmms.Common;
using FatturaFacile.Domain.Cmms;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Cmms.Reorders;

/// <summary>Handles <see cref="RejectCmmsReorderCommand"/>.</summary>
/// <param name="desk">The reorder desk.</param>
/// <param name="requests">The requests.</param>
/// <param name="currentUser">The user.</param>
/// <param name="clock">The clock.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class RejectCmmsReorderCommandHandler(
    CmmsReorderDesk desk,
    IRepository<CmmsReorderRequest> requests,
    ICurrentUserService currentUser,
    IDateTimeProvider clock,
    IUnitOfWork unitOfWork) : IRequestHandler<RejectCmmsReorderCommand, CmmsReorderRequestDto>
{
    /// <inheritdoc/>
    public Task<CmmsReorderRequestDto> Handle(RejectCmmsReorderCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<CmmsReorderRequestDto> HandleCoreAsync(RejectCmmsReorderCommand command, CancellationToken cancellationToken)
    {
        var request = await desk.RequireAsync(command.Id, cancellationToken).ConfigureAwait(false);
        if (!string.Equals(request.Status, CmmsReorderVocabulary.Pending, StringComparison.Ordinal))
        {
            throw CmmsErrors.ReorderNotPending();
        }

        request.Status = CmmsReorderVocabulary.Rejected;
        request.DecidedBy = currentUser.UserId;
        request.DecidedAt = clock.UtcNow;
        if (!string.IsNullOrWhiteSpace(command.Reason))
        {
            request.Notes = string.IsNullOrEmpty(request.Notes) ? command.Reason.Trim() : request.Notes + "\n" + command.Reason.Trim();
        }

        requests.Update(request);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return await desk.DescribeAsync(request, cancellationToken).ConfigureAwait(false);
    }
}
