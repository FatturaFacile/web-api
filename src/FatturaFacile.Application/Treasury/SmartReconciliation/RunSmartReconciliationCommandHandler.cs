// <copyright file="RunSmartReconciliationCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Banking.Statements;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.Treasury;
using MediatR;

namespace FatturaFacile.Application.Treasury.SmartReconciliation;

/// <summary>
/// Refreshes every open line in order and, when asked, books the best proposal when it reaches the auto-apply confidence, is not
/// partial and has no rival within five points. A posting the ledger refuses fails the whole run.
/// </summary>
/// <param name="data">The repositories.</param>
/// <param name="store">The proposal store.</param>
/// <param name="applier">The applier.</param>
/// <param name="settings">The preferences.</param>
/// <param name="reconciler">The statement status.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class RunSmartReconciliationCommandHandler(
    SmartRepositories data,
    SmartProposalStore store,
    SmartProposalApplier applier,
    SmartSettingsReader settings,
    BankLineReconciler reconciler,
    IUnitOfWork unitOfWork)
    : IRequestHandler<RunSmartReconciliationCommand, SmartRunDto>
{
    private const int RivalMargin = 5;

    /// <inheritdoc/>
    public Task<SmartRunDto> Handle(RunSmartReconciliationCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private static bool IsUnambiguous(IReadOnlyList<ReconciliationProposal> proposals, SmartSettings tuning) =>
        proposals[0].Confidence >= tuning.AutoApplyConfidence
        && !string.Equals(proposals[0].Kind, AssessmentKinds.Partial, StringComparison.Ordinal)
        && (proposals.Count == 1 || proposals[0].Confidence - proposals[1].Confidence >= RivalMargin);

    private async Task<SmartRunDto> HandleCoreAsync(RunSmartReconciliationCommand request, CancellationToken cancellationToken)
    {
        var statement = await data.Statements.GetByIdAsync(request.StatementId!.Value, cancellationToken).ConfigureAwait(false)
            ?? throw SmartReconciliationErrors.StatementNotFound();
        var tuning = await settings.ReadAsync(cancellationToken).ConfigureAwait(false);
        var lines = (await data.Lines.ListAsync(l => l.BankStatementId == statement.Id && !l.Reconciled, cancellationToken).ConfigureAwait(false))
            .OrderBy(l => l.LineNumber)
            .ToList();
        var (proposed, applied, none) = (0, 0, 0);
        foreach (var line in lines)
        {
            var proposals = await store.RefreshAsync(line, tuning, cancellationToken).ConfigureAwait(false);
            _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
            if (proposals.Count == 0)
            {
                none++;
                continue;
            }

            proposed += proposals.Count;
            if (request.AutoApply == true && IsUnambiguous(proposals, tuning))
            {
                _ = await applier.ApplyAsync(proposals[0].Id, userId: null, cancellationToken).ConfigureAwait(false);
                _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
                applied++;
            }
        }

        await reconciler.RefreshStatementAsync(statement, cancellationToken).ConfigureAwait(false);
        return new SmartRunDto(proposed, applied, none);
    }
}
