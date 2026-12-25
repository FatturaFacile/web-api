// <copyright file="ReopenIntercompanyRunCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Domain.Intercompany;
using FatturaFacile.Domain.Ledger;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Intercompany;

/// <summary>
/// Handles <see cref="ReopenIntercompanyRunCommand"/>.
/// </summary>
/// <param name="access">The run access.</param>
/// <param name="workflows">The run workflow.</param>
/// <param name="runs">The runs.</param>
/// <param name="currentUser">The signed-in user.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class ReopenIntercompanyRunCommandHandler(
    IntercompanyRunAccess access,
    IntercompanyRunWorkflows workflows,
    IRepository<ConsolidationRun> runs,
    ICurrentUserService currentUser,
    IUnitOfWork unitOfWork)
    : IRequestHandler<ReopenIntercompanyRunCommand, IntercompanyRunWorkflowDto>
{
    /// <inheritdoc />
    public Task<IntercompanyRunWorkflowDto> Handle(ReopenIntercompanyRunCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<IntercompanyRunWorkflowDto> HandleCoreAsync(ReopenIntercompanyRunCommand request, CancellationToken cancellationToken)
    {
        var (run, _) = await access.GetAsync(request.RunId, cancellationToken).ConfigureAwait(false);
        var row = await workflows.FindAtAsync(run.Id, request.ExpectedVersion!.Value, cancellationToken).ConfigureAwait(false);
        var from = IntercompanyRunWorkflows.StatusOf(run, row);
        if (!IntercompanyRunWorkflows.IsClosed(from))
        {
            throw IntercompanyErrors.RunNotLocked();
        }

        if (run.IsLocked)
        {
            run.Reopen();
            runs.Update(run);
        }

        await workflows.MoveAsync(run, row, new IntercompanyRunMove(from, IntercompanyVocabulary.Review, "reopen", request.Reason!.Trim(), currentUser.UserId), cancellationToken).ConfigureAwait(false);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return await workflows.PresentAsync(run, cancellationToken).ConfigureAwait(false);
    }
}
