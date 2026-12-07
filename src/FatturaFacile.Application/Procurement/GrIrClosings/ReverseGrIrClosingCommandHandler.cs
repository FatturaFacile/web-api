// <copyright file="ReverseGrIrClosingCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Procurement.GrIrClosings;

/// <summary>
/// Handles <see cref="ReverseGrIrClosingCommand"/>.
/// </summary>
/// <param name="loader">The closing finder.</param>
/// <param name="reverser">The accrual reverser.</param>
/// <param name="currentUser">The current user.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class ReverseGrIrClosingCommandHandler(GrIrClosingLoader loader, GrIrClosingReverser reverser, ICurrentUserService currentUser, IUnitOfWork unitOfWork)
    : IRequestHandler<ReverseGrIrClosingCommand, GrIrClosingRunDto>
{
    /// <inheritdoc/>
    public Task<GrIrClosingRunDto> Handle(ReverseGrIrClosingCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<GrIrClosingRunDto> HandleCoreAsync(ReverseGrIrClosingCommand request, CancellationToken cancellationToken)
    {
        var run = await loader.FindAsync(request.Id, cancellationToken).ConfigureAwait(false) ?? throw GrIrClosingErrors.ClosingMissing();
        await reverser.ReverseAsync(run, request.Reason, request.ReversalDate, currentUser.UserId, cancellationToken).ConfigureAwait(false);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return GrIrClosingPresenter.MapRun(run, await loader.LinesAsync(run.Id, cancellationToken).ConfigureAwait(false));
    }
}
