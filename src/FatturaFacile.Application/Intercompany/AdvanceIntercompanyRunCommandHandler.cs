// <copyright file="AdvanceIntercompanyRunCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.Ledger.Consolidation;
using FatturaFacile.Domain.Intercompany;
using FatturaFacile.Domain.Ledger;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Intercompany;

/// <summary>
/// Handles <see cref="AdvanceIntercompanyRunCommand"/>.
/// </summary>
/// <param name="access">The run access.</param>
/// <param name="workflows">The run workflow.</param>
/// <param name="sender">The mediator, to verify the run before its review.</param>
/// <param name="runs">The runs.</param>
/// <param name="clock">The clock.</param>
/// <param name="currentUser">The signed-in user.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class AdvanceIntercompanyRunCommandHandler(
    IntercompanyRunAccess access,
    IntercompanyRunWorkflows workflows,
    ISender sender,
    IRepository<ConsolidationRun> runs,
    IDateTimeProvider clock,
    ICurrentUserService currentUser,
    IUnitOfWork unitOfWork)
    : IRequestHandler<AdvanceIntercompanyRunCommand, IntercompanyRunWorkflowDto>
{
    /// <inheritdoc />
    public Task<IntercompanyRunWorkflowDto> Handle(AdvanceIntercompanyRunCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<IntercompanyRunWorkflowDto> HandleCoreAsync(AdvanceIntercompanyRunCommand request, CancellationToken cancellationToken)
    {
        var (run, _) = await access.GetAsync(request.RunId, cancellationToken).ConfigureAwait(false);
        var row = await workflows.FindAtAsync(run.Id, request.ExpectedVersion!.Value, cancellationToken).ConfigureAwait(false);
        var from = IntercompanyRunWorkflows.StatusOf(run, row);
        var to = request.To!;
        if (!IntercompanyRunWorkflows.Allowed(from).Contains(to, StringComparer.Ordinal))
        {
            throw IntercompanyRunWorkflows.IsClosed(from) ? IntercompanyErrors.RunLocked() : IntercompanyErrors.IllegalTransition(from, to);
        }

        var action = "advance";
        if (string.Equals(to, IntercompanyVocabulary.Review, StringComparison.Ordinal))
        {
            var verification = await sender.Send(new VerifyConsolidationRunQuery(run.Id), cancellationToken).ConfigureAwait(false);
            if (!verification.IsValid)
            {
                throw IntercompanyErrors.InputsChanged();
            }
        }
        else if (string.Equals(to, IntercompanyVocabulary.Locked, StringComparison.Ordinal))
        {
            action = "lock";
            run.Lock(clock.UtcNow, currentUser.UserId);
            runs.Update(run);
        }
        else if (string.Equals(to, IntercompanyVocabulary.Posted, StringComparison.Ordinal))
        {
            action = "post";
        }

        await workflows.MoveAsync(run, row, new IntercompanyRunMove(from, to, action, Reason: null, currentUser.UserId), cancellationToken).ConfigureAwait(false);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return await workflows.PresentAsync(run, cancellationToken).ConfigureAwait(false);
    }
}
