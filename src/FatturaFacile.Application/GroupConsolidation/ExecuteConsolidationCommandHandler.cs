// <copyright file="ExecuteConsolidationCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.GroupConsolidation;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.GroupConsolidation;

/// <summary>Handles <see cref="ExecuteConsolidationCommand"/>.</summary>
/// <param name="views">The views.</param>
/// <param name="validation">The validation.</param>
/// <param name="store">The store.</param>
/// <param name="auditor">The auditor.</param>
/// <param name="unitOfWork">The unitOfWork.</param>
/// <param name="time">The clock.</param>
public sealed class ExecuteConsolidationCommandHandler(PerimeterViews views, GroupValidationService validation, GroupRunStore store, PerimeterAuditor auditor, IUnitOfWork unitOfWork, TimeProvider time)
    : IRequestHandler<ExecuteConsolidationCommand, ExecutionResultDto>
{
    /// <inheritdoc/>
    public Task<ExecutionResultDto> Handle(ExecuteConsolidationCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<ExecutionResultDto> HandleCoreAsync(ExecuteConsolidationCommand request, CancellationToken cancellationToken)
    {
        var perimeter = await views.RequireOpenAsync(request.PerimeterId, cancellationToken).ConfigureAwait(false);
        var (report, input) = await validation.CheckAsync(perimeter, cancellationToken).ConfigureAwait(false);
        if (!report.Ready)
        {
            List<ConsolidationCheckDto> failed = [.. report.Checks.Where(c => !c.Ok && string.Equals(c.Severity, GroupValidationService.Error, StringComparison.Ordinal))];
            List<ConsolidationCheckDto> located = [.. failed.Where(c => c.NodeId is not null)];
            var blocking = located.Count > 0 ? located : failed;
            throw GroupConsolidationErrors.ValidationFailed(blocking.Count, blocking.Count > 0 ? blocking[0].Code : "validation_failed");
        }

        var result = GroupConsolidationEngine.Run(input);
        var journals = await store.ReplaceAsync(perimeter, result, request.TranslateOnly, cancellationToken).ConfigureAwait(false);
        var now = time.GetUtcNow().UtcDateTime;
        perimeter.Status = request.TranslateOnly ? GroupConsolidationVocabulary.StatusTranslated : GroupConsolidationVocabulary.StatusEliminated;
        perimeter.ExecutedAt = now;
        perimeter.FinalizedAt = null;
        if (request.Finalize && !request.TranslateOnly)
        {
            perimeter.Status = GroupConsolidationVocabulary.StatusFinalized;
            perimeter.FinalizedAt = now;
        }

        await auditor.RecordAsync(perimeter.Id, "executed", new { status = perimeter.Status, journals, totals = result.Totals, warnings = result.Warnings.Count }, cancellationToken).ConfigureAwait(false);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return new ExecutionResultDto
        {
            Perimeter = await views.ViewAsync(perimeter, cancellationToken).ConfigureAwait(false),
            JournalsCount = journals,
            Totals = result.Totals,
            Warnings = result.Warnings,
        };
    }
}
