// <copyright file="RunGrIrClosingCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.Procurement;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Procurement.GrIrClosings;

/// <summary>
/// Handles <see cref="RunGrIrClosingCommand"/>. The closing is stored by one save; when a concurrent request stored the
/// same period first (the unique period index of the tenant refuses the second save) the handler answers with that closing
/// instead of failing, as Laravel does.
/// </summary>
/// <param name="closer">The period closer.</param>
/// <param name="currentUser">The current user.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class RunGrIrClosingCommandHandler(GrIrPeriodCloser closer, ICurrentUserService currentUser, IUnitOfWork unitOfWork)
    : IRequestHandler<RunGrIrClosingCommand, RunGrIrClosingResult>
{
    /// <inheritdoc/>
    public Task<RunGrIrClosingResult> Handle(RunGrIrClosingCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<RunGrIrClosingResult> HandleCoreAsync(RunGrIrClosingCommand request, CancellationToken cancellationToken)
    {
        try
        {
            var result = await closer.RunAsync(request.Period!, currentUser.UserId, cancellationToken).ConfigureAwait(false);
            if (result.Created && string.Equals(result.Run.ReversalStatus, GrIrClosingStatuses.ReversalPosted, StringComparison.Ordinal))
            {
                _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
            }

            return result;
        }
        catch (UniqueConstraintViolationException)
        {
            return await closer.ExistingAsync(request.Period!, cancellationToken).ConfigureAwait(false);
        }
    }
}
